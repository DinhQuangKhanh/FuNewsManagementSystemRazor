using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.Reports;

public class Reports : PageModel
{
    private readonly IReportRepository _reportRepository;
    
    public Reports(IReportRepository reportRepository)
    {
        _reportRepository = reportRepository;
    }
    
    [BindProperty]
    public DateTime StartDate { get; set; }

    [BindProperty]
    public DateTime EndDate { get; set; }

    public List<NewsArticle> ReportData { get; set; } = new List<NewsArticle>();

    public void OnGet()
    {
    }
    
    public IActionResult OnPost()
    {
        if (StartDate > EndDate)
        {
            ModelState.AddModelError("", "Start date must be before end date.");
            return Page();
        }

        ReportData = _reportRepository.GenerateReport(StartDate, EndDate);
        return Page();
    }
}