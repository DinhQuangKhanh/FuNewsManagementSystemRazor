using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.SystemAccounts;

public class Details : PageModel
{
    private readonly IAccountRepository _accountRepository;

    public Details(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public SystemAccount SystemAccount { get; set; } = default!;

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
}