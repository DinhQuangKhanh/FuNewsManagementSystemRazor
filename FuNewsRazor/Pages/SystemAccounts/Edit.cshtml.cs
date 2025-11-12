using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.SystemAccounts;

public class Edit : PageModel
{
    private readonly IAccountRepository _accountRepository;

    public Edit(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    [BindProperty] public SystemAccount SystemAccount { get; set; } = default!;

    public IActionResult OnGet(short? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var message = "";
        var systemaccount = _accountRepository.GetAccount((int)id, out message);
        if (!string.IsNullOrEmpty(message))
        {
            return NotFound();
        }

        SystemAccount = systemaccount;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var message = "";
        _accountRepository.UpdateAccount((int)SystemAccount.AccountId, SystemAccount, out message);
        if (!string.IsNullOrEmpty(message))
        {
            ModelState.Clear();
            ModelState.AddModelError(string.Empty, message);
            return Page();
        }

        return RedirectToPage("./Index");
    }
}