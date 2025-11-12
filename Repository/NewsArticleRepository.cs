using BusinessObject.Models;
using BusinessObject.VM;
using DataAccess;

namespace Repository;

public class NewsArticleRepository :  INewsArticleRepository
{
    private readonly NewsArticleDAO newsArticleDAO;

    public NewsArticleRepository(NewsArticleDAO _newsArticleDAO)
    {
        newsArticleDAO = _newsArticleDAO;
    }
    
    public void Create(int accountID, NewsArticle newsArticle, out string message)
    => newsArticleDAO.Create(accountID, newsArticle, out message);

    public void Update(int id, int accountId, NewsArticle newsArticleUpdate, out NewsArticle newsArticleAfterUpdate,
        out string message)
    => newsArticleDAO.Update(id, accountId, newsArticleUpdate, out newsArticleAfterUpdate, out message);

    public void Delete(int id, out string message)
    => newsArticleDAO.Delete(id, out message);
    
    public List<NewsArticleViewModel> GetNewsArticles(int role, out string message)
    => newsArticleDAO.GetNewsArticles(role, out message);

    public NewsArticle GetNewsArticle(string id, int role, out string message)
    => newsArticleDAO.GetNewsArticle(id, role, out message);

    public List<NewsArticleViewModel> GetNewsArticlesByCreated(int createdId, out string message)
    => newsArticleDAO.GetNewsArticlesByCreated(createdId, out message);
}