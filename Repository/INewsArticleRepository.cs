using BusinessObject.Models;
using BusinessObject.VM;

namespace Repository;

public interface INewsArticleRepository
{
    void Create(int accountID, NewsArticle newsArticle, out string message);
    void Update(int id, int accountId, NewsArticle newsArticleUpdate, out NewsArticle newsArticleAfterUpdate, out string message);
    void Delete(int id, out string message);
    List<NewsArticleViewModel> GetNewsArticles(int role, out string message);
    NewsArticle GetNewsArticle(string id, int role, out string message);
    List<NewsArticleViewModel> GetNewsArticlesByCreated(int createdId, out string message);
}