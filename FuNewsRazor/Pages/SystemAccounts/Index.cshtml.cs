using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.SystemAccounts;

public class Index : PageModel
{
    private readonly IAccountRepository _accountRepository;

    public Index(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public IList<SystemAccount> SystemAccount { get; set; } = new List<SystemAccount>();

    [BindProperty(SupportsGet = true)] public string? SearchTerm { get; set; }

    public void OnGet()
    {
        var message = "";
        SystemAccount = _accountRepository.GetAccounts(out message);

        if (!string.IsNullOrEmpty(SearchTerm))
        {
            SystemAccount = SystemAccount
                .Where(a => a.AccountName.Contains(SearchTerm, System.StringComparison.OrdinalIgnoreCase) ||
                            a.AccountEmail.Contains(SearchTerm, System.StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}