using BusinessObject.Models;
using DataAccess;

namespace Repository;

public class ReportRepository : IReportRepository
{
    private readonly ReportDAO reportDAO;

    public ReportRepository(ReportDAO _reportDAO)
    {
        reportDAO = _reportDAO;
    }

    public List<NewsArticle> GenerateReport(DateTime startDate, DateTime endDate)
    => reportDAO.GenerateReport(startDate, endDate);
}