using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using BusinessObject.Models;
using BusinessObject.VM;
using Repository;

namespace FuNewsRazor.Pages.NewsArticles;

public class Details : PageModel
{
    private readonly INewsArticleRepository _newsArticleRepository;
    private readonly SignalRServer _signalRServer;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public Details(INewsArticleRepository newsArticleRepository, SignalRServer signalRServer,
        IHttpContextAccessor httpContextAccessor)
    {
        _newsArticleRepository = newsArticleRepository;
        _signalRServer = signalRServer;
        _httpContextAccessor = httpContextAccessor;
    }

    public NewsArticle NewsArticle { get; set; } = default!;
    public AccountViewModel.AccountComment? accountComment { get; set; }

    [BindProperty] public int NewsArticleId { get; set; }

    public IActionResult OnGet(string? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = _httpContextAccessor.HttpContext?.User;

        int role = int.TryParse(user?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value, out int parsedRole)
            ? parsedRole
            : 0;
        int accountId =
            int.TryParse(user?.Claims.FirstOrDefault(c => c.Type == "AccountID")?.Value, out int parsedAccountId)
                ? parsedAccountId
                : 0;

        var message = "";
        var newsarticle = _newsArticleRepository.GetNewsArticle(id, 0, out message);

        if (newsarticle != null)
        {
            NewsArticle = newsarticle;
            return Page();
        }

        return NotFound();
    }
}