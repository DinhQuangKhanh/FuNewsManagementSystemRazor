using BusinessObject.Models;

namespace Repository;

public interface IReportRepository
{
    List<NewsArticle> GenerateReport(DateTime startDate, DateTime endDate);
}