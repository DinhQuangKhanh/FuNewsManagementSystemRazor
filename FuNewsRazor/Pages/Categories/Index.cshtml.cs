using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.Categories;

public class Index : PageModel
{
    private readonly ICategoryRepository _categoryRepository;

    public Index(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public IList<Category> Category { get; set; } = new List<Category>();

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    public void OnGet()
    {
        var message = "";
        Category = _categoryRepository.GetCategories(out message);

        if (!string.IsNullOrEmpty(SearchTerm))
        {
            Category = Category
                .Where(c => c.CategoryName.Contains(SearchTerm, System.StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        ViewData["ParentCategoryId"] = _categoryRepository.GetCategories(out message);
    }
}