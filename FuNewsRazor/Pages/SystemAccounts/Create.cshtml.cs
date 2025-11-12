using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.SystemAccounts;

//[Authorize(Roles ="Admin")]
public class Create : PageModel
{
    private readonly IAccountRepository _accountRepository;

    public Create(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty] public SystemAccount SystemAccount { get; set; } = default!;

    // For more information, see https://aka.ms/RazorPagesCRUD.
    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var message = "";
        _accountRepository.CreateAccount(SystemAccount, out message);
        if (!string.IsNullOrEmpty(message))
        {
            ModelState.AddModelError(string.Empty, message);
            return Page();
        }

        return RedirectToPage("./Index");
    }
}