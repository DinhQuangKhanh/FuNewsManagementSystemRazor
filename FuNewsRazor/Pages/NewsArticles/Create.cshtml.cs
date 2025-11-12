using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Repository;

namespace FuNewsRazor.Pages.NewsArticles;

public class Create : PageModel
{
    private readonly INewsArticleRepository _newsArticleRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IAccountRepository _accountRepository;

    public Create(INewsArticleRepository newsArticleRepository, ICategoryRepository categoryRepository,
        IAccountRepository accountRepository)
    {
        _newsArticleRepository = newsArticleRepository;
        _categoryRepository = categoryRepository;
        _accountRepository = accountRepository;
    }

    public IActionResult OnGet()
    {
        var message = "";

        var categories = _categoryRepository.GetCategories(out message);
        if (!string.IsNullOrEmpty(message))
        {
            TempData["Message"] = message;
            return Page();
        }

        ViewData["CategoryId"] = new SelectList(categories, "CategoryId", "CategoryName");

        var accounts = _accountRepository.GetAccounts(out message);
        if (!string.IsNullOrEmpty(message))
        {
            TempData["Message"] = message;
            return Page();
        }

        ViewData["CreatedById"] = new SelectList(accounts, "AccountId", "FullName");

        return Page();
    }


    [BindProperty] public NewsArticle NewsArticle { get; set; } = default!;

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var message = "";

        var accountID = Int32.Parse(User.FindFirst("AccountID").Value);
        _newsArticleRepository.Create(accountID, NewsArticle, out message);

        if (!string.IsNullOrEmpty(message))
        {
            ModelState.AddModelError(string.Empty, message);
            return Page();
        }

        return RedirectToPage("./Index");
    }
}
