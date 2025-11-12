using BusinessObject.Models;
using BusinessObject.VM;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DataAccess;

public class NewsArticleDAO
{
    private readonly FunewsManagementContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public NewsArticleDAO(IHttpContextAccessor httpContextAccessor, FunewsManagementContext context)
    {
        _httpContextAccessor = httpContextAccessor;
        _context = context;
    }

    public void Create(int accountId, NewsArticle newsArticle, out string message)
    {
        message = "";
        if (newsArticle == null)
        {
            message = "News article is not created!";
            return;
        }

        newsArticle.CreatedById = (short)accountId;
        newsArticle.CreatedDate = DateTime.Now;

        _context.NewsArticles.Add(newsArticle);
        _context.SaveChanges();
    }


    public void Delete(int id, out string message)
    {
        message = "";
        if (id == 0)
        {
            message = "News article ID is invalid!";
            return;
        }

        var newsArticle = GetNewsArticle(id.ToString(), GetUserRole(), out message);
        if (newsArticle == null || !string.IsNullOrEmpty(message)) return;

        _context.NewsArticles.Remove(newsArticle);
        _context.SaveChanges();
    }

    public NewsArticle GetNewsArticle(string id, int role, out string message)
    {
        message = "";
        if (id == null)
        {
            message = "News article ID is invalid!";
            return null;
        }

        var query = QueryNewsWithIncludes();

        NewsArticle article = (role == 1)
            ? query.FirstOrDefault(x => x.NewsArticleId == id)
            : query.FirstOrDefault(x => x.NewsArticleId == id && x.NewsStatus == true);

        if (article == null)
        {
            message = "News article not found!";
        }

        return article;
    }

    public List<NewsArticleViewModel> GetNewsArticles(int role, out string message)
    {
        message = "";
        try
        {
            var articles = _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .GroupJoin(_context.SystemAccounts,
                    news => news.UpdatedById,
                    acc => acc.AccountId,
                    (news, updatedByJoin) => new { news, updatedByJoin })
                .SelectMany(
                    x => x.updatedByJoin.DefaultIfEmpty(),
                    (x, updatedBy) => new NewsArticleViewModel
                    {
                        NewsArticleID = x.news.NewsArticleId,
                        NewsTitle = x.news.NewsTitle,
                        Headline = x.news.Headline,
                        CreatedDate = x.news.CreatedDate,
                        NewsSource = x.news.NewsSource,
                        NewsStatus = x.news.NewsStatus,
                        ModifiedDate = x.news.ModifiedDate,
                        CategoryID = x.news.CategoryId,
                        CategoryName = x.news.Category.CategoryName,
                        CreatedByName = x.news.CreatedBy.AccountName,
                        CreatedByID = x.news.CreatedById,
                        UpdatedByName = updatedBy != null ? updatedBy.AccountName : "N/A"
                    })
                .ToList();

            if (role != 1)
                articles = articles.Where(x => x.NewsStatus == true).ToList();

            if (!articles.Any())
                message = "No news articles found.";

            return articles;
        }
        catch (Exception ex)
        {
            message = $"Error: {ex.Message}";
            return new List<NewsArticleViewModel>();
        }
    }

    public List<NewsArticleViewModel> GetNewsArticlesByCreated(int createdById, out string message)
    {
        message = "";

        var articles = _context.NewsArticles
            .Include(x => x.Category)
            .Include(x => x.CreatedBy)
            .GroupJoin(_context.SystemAccounts,
                news => news.UpdatedById,
                acc => acc.AccountId,
                (news, updatedByJoin) => new { news, updatedByJoin })
            .SelectMany(
                x => x.updatedByJoin.DefaultIfEmpty(),
                (x, updatedBy) => new NewsArticleViewModel
                {
                    NewsArticleID = x.news.NewsArticleId,
                    NewsTitle = x.news.NewsTitle,
                    Headline = x.news.Headline,
                    CreatedDate = x.news.CreatedDate,
                    NewsSource = x.news.NewsSource,
                    NewsStatus = x.news.NewsStatus,
                    ModifiedDate = x.news.ModifiedDate,
                    CategoryID = x.news.CategoryId,
                    CategoryName = x.news.Category.CategoryName,
                    CreatedByName = x.news.CreatedBy.AccountName,
                    CreatedByID = x.news.CreatedById,
                    UpdatedByName = updatedBy != null ? updatedBy.AccountName : "N/A"
                })
            .Where(x => x.CreatedByID == createdById)
            .ToList();

        if (!articles.Any())
            message = "No articles found for this creator.";

        return articles;
    }

    public void Update(int id, int accountId, NewsArticle updateData, out NewsArticle result, out string message)
    {
        result = updateData;
        message = "";

        if (id == 0)
        {
            message = "Invalid article ID!";
            return;
        }

        var existing = GetNewsArticle(id.ToString(), GetUserRole(), out message);
        if (existing == null || !string.IsNullOrEmpty(message))
        {
            return;
        }

        if (IsTitleExists(updateData.NewsTitle) && updateData.NewsTitle != existing.NewsTitle)
        {
            message = "Title already exists!";
            return;
        }

        existing.Headline = updateData.Headline;
        existing.NewsContent = updateData.NewsContent;
        existing.NewsSource = updateData.NewsSource;
        existing.NewsTitle = updateData.NewsTitle;
        existing.UpdatedById = (short)accountId;
        existing.CategoryId = updateData.CategoryId;
        existing.ModifiedDate = DateTime.Now;

        var category = _context.Categories.FirstOrDefault(c => c.CategoryId == updateData.CategoryId);
        if (category != null && category.IsActive == true)
        {
            existing.NewsStatus = updateData.NewsStatus;
        }

        _context.Update(existing);
        _context.SaveChanges();

        result = updateData;
    }

    private IQueryable<NewsArticle> QueryNewsWithIncludes()
    {
        return _context.NewsArticles
            .Include(n => n.Category)
            .Include(n => n.CreatedBy);
    }

    private bool IsTitleExists(string title)
    {
        return _context.NewsArticles.Any(x => x.NewsTitle == title);
    }

    private int GetUserRole()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        return 0;
    }
}