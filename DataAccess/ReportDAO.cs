using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public class ReportDAO
{
    private FunewsManagementContext _context;

    public ReportDAO(FunewsManagementContext context)
    {
        _context = context;
    }
    
    public List<NewsArticle> GenerateReport(DateTime startDate, DateTime endDate)
    {

        return _context.NewsArticles
            .Include(n => n.CreatedBy)
            .Where(n => n.CreatedDate >= startDate && n.CreatedDate <= endDate)
            .OrderByDescending(n => n.CreatedDate)
            .ToList();
    }
}