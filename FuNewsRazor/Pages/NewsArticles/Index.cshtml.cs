using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using BusinessObject.VM;
using Microsoft.AspNetCore.Mvc;
using Repository;

namespace FuNewsRazor.Pages.NewsArticles;

public class Index : PageModel
{
    private readonly INewsArticleRepository _newsArticleRepository;

    public Index(INewsArticleRepository newsArticalRepository)
    {
        _newsArticleRepository = newsArticalRepository;
    }

    public string SearchString { get; set; } = string.Empty;
    public List<NewsArticleViewModel> NewsArticle { get; set; } = new List<NewsArticleViewModel>();

    public void OnGet(string searchString, bool? history)
    {
        try
        {
            var roleClaim = User.FindFirst(ClaimTypes.Role);
            int role = (roleClaim == null || string.IsNullOrEmpty(roleClaim.Value)) ? 0 :
                int.TryParse(roleClaim.Value, out var parsedRole) ? parsedRole : 0;

            var message = "";
            var newsArticles = _newsArticleRepository.GetNewsArticles(role, out message);

            if (!string.IsNullOrEmpty(message))
            {
                TempData["Message"] = $"Error fetching news articles: {message}";
            }

            SearchString = searchString;

            if (!string.IsNullOrEmpty(searchString))
            {
                newsArticles = newsArticles
                    .Where(n => (n.NewsTitle?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false)
                                || (n.Headline?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();
            }

            if (history == true)
            {
                var accountIdClaim = User.FindFirst("AccountID")?.Value;
                if (!string.IsNullOrEmpty(accountIdClaim) && int.TryParse(accountIdClaim, out int accountId))
                {
                    newsArticles = newsArticles.Where(n => n.CreatedByID == (short)accountId).ToList();
                }
            }

            if (!newsArticles.Any())
            {
                TempData["Message"] = "No articles found.";
            }

            NewsArticle = newsArticles;
        }
        catch (Exception ex)
        {
            TempData["Message"] = $"Exception in OnGet: {ex.Message}";
            NewsArticle = new List<NewsArticleViewModel>();
        }
    }
}