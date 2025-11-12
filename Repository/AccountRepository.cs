using BusinessObject.Models;
using BusinessObject.VM;
using DataAccess;
using Microsoft.AspNetCore.Http;

namespace Repository;

public class AccountRepository : IAccountRepository
{
    private readonly AccountDAO accountDAO;
    
    public AccountRepository(AccountDAO _accountDAO)
    {
        accountDAO = _accountDAO;
    }


    public List<SystemAccount> GetAccounts(out string message)
    => accountDAO.GetAccounts(out message);

    public void CreateAccount(SystemAccount newAccount, out string message)
    => accountDAO.CreateAccount(newAccount, out message);

    public void UpdateAccount(int id, SystemAccount updateAccount, out string message)
    => accountDAO.UpdateAccount(id, updateAccount, out message);

    public void DeleteAccount(int id, out string message)
    => accountDAO.DeleteAccount(id, out message);

    public List<SystemAccount> SearchAccount(string searchNameAccount)
    => accountDAO.SearchAccount(searchNameAccount);

    public Task<(int role, string message)> Login(AccountViewModel.AccountLogin accountLogin, HttpContext httpContext)
    => accountDAO.Login(accountLogin, httpContext);

    public Task<string> Logout(HttpContext httpContext)
    => accountDAO.Logout(httpContext);

    public SystemAccount GetAccount(int id, out string message)
    => accountDAO.GetAccount(id, out message);

    public string GetAccountName(int accountID, out string message)
    => accountDAO.GetAccountName(accountID, out message);
}