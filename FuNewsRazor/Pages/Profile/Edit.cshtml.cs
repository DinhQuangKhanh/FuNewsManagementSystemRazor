using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using BusinessObject.Models;
using Repository;
using Services;

namespace FUNewsRazor.Pages.Profile;

public class Edit : PageModel
{
    private readonly IAccountRepository _accountRepository;
    private readonly RoleServices _roleService;

    public Edit(IAccountRepository accountRepository, RoleServices roleService)
    {
        _accountRepository = accountRepository;
        _roleService = roleService;
    }

    [BindProperty] public SystemAccount Account { get; set; }

    public List<SelectListItem> RoleList { get; set; }

    public IActionResult OnGet()
    {
        var accountIdClaim = User.FindFirst("AccountID")?.Value;
        if (string.IsNullOrEmpty(accountIdClaim))
        {
            return RedirectToPage("/Authentication/AccessDenied");
        }

        int accountID = int.Parse(accountIdClaim);
        string message;
        Account = _accountRepository.GetAccount(accountID, out message);

        if (!string.IsNullOrEmpty(message))
        {
            ModelState.AddModelError(string.Empty, message);
            return Page();
        }

        RoleList = _roleService.GetRoles();

        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            RoleList = _roleService.GetRoles();
            return Page();
        }

        int accountID = int.Parse(User.FindFirst("AccountID")?.Value);
        string message;
        _accountRepository.UpdateAccount(accountID, Account, out message);

        if (!string.IsNullOrEmpty(message))
        {
            ModelState.AddModelError(string.Empty, message);
            RoleList = _roleService.GetRoles();
            return Page();
        }

        TempData["Message"] = "Account updated successfully.";
        return RedirectToPage("Details");
    }
}