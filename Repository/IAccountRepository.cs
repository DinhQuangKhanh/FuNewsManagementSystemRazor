using BusinessObject.Models;
using BusinessObject.VM;
using Microsoft.AspNetCore.Http;

namespace Repository;

public interface IAccountRepository
{
    List<SystemAccount> GetAccounts(out string message);
    void CreateAccount(SystemAccount newAccount, out string message);
    void UpdateAccount(int id, SystemAccount updateAccount, out string message);
    void DeleteAccount(int id, out string message);
    List<SystemAccount> SearchAccount(string searchNameAccount);
    Task<(int role, string message)> Login(AccountViewModel.AccountLogin accountLogin, HttpContext httpContext);
    Task<string> Logout(HttpContext httpContext);
    SystemAccount GetAccount(int id, out string message);
    string GetAccountName(int accountID, out string message);
}