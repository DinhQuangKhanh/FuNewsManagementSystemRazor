using BusinessObject.VM;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages;

public class Authentication : PageModel
{
    private readonly IAccountRepository _accountRepository;
    
    public Authentication(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }
    
    public void OnGet()
    {
        Page();
    }
    
    [BindProperty]
    public AccountViewModel.AccountLogin AccountLogin { get; set; } = new();

    public async Task<IActionResult> OnPostLoginAsync()
    {
        var (role, message) = await _accountRepository.Login(AccountLogin, HttpContext);

        if (!string.IsNullOrEmpty(message))
        {
            ModelState.AddModelError(string.Empty, message);
            return Page();
        }

        return role switch
        {
            1 => RedirectToPage("/Categories/Index"), // Staff
            2 => RedirectToPage("Index", "NewsArticles", new { area = "Lecturer" }), // Lecture
            3 => RedirectToPage("/SystemAccounts/Index"), // Admin
            _ => NotFound()
        };
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        var message = await _accountRepository.Logout(HttpContext);
        return RedirectToPage("Index", "NewsArticles");
    }

    public IActionResult AccessDenied()
    {
        return Page();
    }
}