using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FUNewsRazor.Pages.Profile;

public class Details : PageModel
{
    private readonly IAccountRepository _accountRepository;

    public Details(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public SystemAccount Account { get; set; }

    public IActionResult OnGet()
    {
        // Lấy AccountID từ Claims
        var accountIdClaim = User.FindFirst("AccountID")?.Value;
        if (string.IsNullOrEmpty(accountIdClaim))
        {
            return RedirectToPage("/Authentication/AccessDenied");
        }

        int accountID = int.Parse(accountIdClaim);

        var message = "";
        Account = _accountRepository.GetAccount(accountID, out message);

        if (!string.IsNullOrEmpty(message))
        {
            ModelState.AddModelError(string.Empty, message);
            return Page();
        }

        return Page();
    }
}