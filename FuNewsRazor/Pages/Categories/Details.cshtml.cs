using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.Categories;

public class Details : PageModel
{
    private readonly ICategoryRepository _categoryRepository;
    
    public Details(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }
    public Category Category { get; set; } = default!;

    public IActionResult OnGetAsync(short? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var message = "";
        var category = _categoryRepository.GetCategory((int)id, out message);

        if (category is not null)
        {
            Category = category;

            return Page();
        }

        return NotFound();
    }
}