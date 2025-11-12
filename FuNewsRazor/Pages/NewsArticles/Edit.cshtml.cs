using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using BusinessObject.Models;
using Repository;

namespace FuNewsRazor.Pages.NewsArticles;

public class Edit : PageModel
{
    private readonly INewsArticleRepository _newsArticleRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IAccountRepository _accountRepository;

    public Edit(INewsArticleRepository newsArticleRepository, ICategoryRepository categoryRepository,
        IAccountRepository accountRepository)
    {
        _newsArticleRepository = newsArticleRepository;
        _categoryRepository = categoryRepository;
        _accountRepository = accountRepository;
    }

    [BindProperty] public NewsArticle NewsArticle { get; set; } = default!;

    public IActionResult OnGet(string? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var roleClaim = User.FindFirst(ClaimTypes.Role);
        int role = (roleClaim == null || string.IsNullOrEmpty(roleClaim.Value)) ? 0 :
            int.TryParse(roleClaim.Value, out var parsedRole) ? parsedRole : 0;

        var message = "";
        var newsarticle = _newsArticleRepository.GetNewsArticle(id, role, out message);
        if (!string.IsNullOrEmpty(message))
        {
            return NotFound();
        }

        NewsArticle = newsarticle;

        ViewData["CategoryId"] = new SelectList(
            _categoryRepository.GetCategories(out message),
            "CategoryId",
            "CategoryName"
        );

        ViewData["CreatedById"] = new SelectList(
            _accountRepository.GetAccounts(out message),
            "AccountId",
            "FullName"
        );

        return Page();
    }


    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var message = "";
        NewsArticle newsArticle = new NewsArticle();
        _newsArticleRepository.Update(Int32.Parse(NewsArticle.NewsArticleId),
            Int32.Parse(User.FindFirst("AccountID").Value), NewsArticle, out newsArticle, out message);
        if (!string.IsNullOrEmpty(message))
        {
            ModelState.Clear();
            ModelState.AddModelError(string.Empty, message);
            return Page();
        }

        return RedirectToPage("./Index");
    }
}