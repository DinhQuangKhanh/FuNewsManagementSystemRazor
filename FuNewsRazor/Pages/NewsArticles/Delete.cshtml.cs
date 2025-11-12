using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.NewsArticles;

public class Delete : PageModel
{
    private readonly INewsArticleRepository _newsArticleRepository;

    public Delete(INewsArticleRepository newsArticleRepository)
    {
        _newsArticleRepository = newsArticleRepository;
    }

    [BindProperty] public NewsArticle NewsArticle { get; set; } = default!;

    public IActionResult OnGet(string? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var message = "";
        var newsarticle = _newsArticleRepository.GetNewsArticle(id, 0, out message);

        if (newsarticle is not null)
        {
            NewsArticle = newsarticle;

            return Page();
        }


        return NotFound();
    }

    public IActionResult OnPost(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var message = "";
        _newsArticleRepository.Delete((int)id, out message);
        if (!string.IsNullOrEmpty(message))
        {
            ModelState.Clear();
            ModelState.AddModelError(string.Empty, message);
            return Page();
        }

        return RedirectToPage("./Index");
    }
}