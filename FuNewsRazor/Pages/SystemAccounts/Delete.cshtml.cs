using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.SystemAccounts;

public class Delete : PageModel
{
    private readonly IAccountRepository _accountRepository;

    public Delete(IAccountRepository accountRepository)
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

        if (systemaccount is not null)
        {
            SystemAccount = systemaccount;

            return Page();
        }

        return NotFound();
    }

    public IActionResult OnPost(short? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var message = "";
        var systemaccount = _accountRepository.GetAccount((int)id, out message);
        if (systemaccount != null)
        {
            SystemAccount = systemaccount;
            _accountRepository.DeleteAccount((int)id, out message);
            if (!string.IsNullOrEmpty(message))
            {
                ModelState.AddModelError(string.Empty, message);
                return Page();
            }
        }

        return RedirectToPage("./Index");
    }
}