using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.Categories;

public class Delete : PageModel
{
    private readonly ICategoryRepository _categoryRepository;
    
    public Delete(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }
    
    [BindProperty]
    public Category Category { get; set; }
    
    [TempData]
    public string? ErrorMessage { get; set; }
    
    public IActionResult OnGet(short? id)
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

        ErrorMessage = "Category not found!";
        return RedirectToPage("./Index");
    }
    
    public IActionResult OnPost(short? id)
    {
        if (id == null)
        {
            ErrorMessage = "Invalid category ID!";
            return RedirectToPage("./Index");
        }

        var message = "";
        var category = _categoryRepository.GetCategory((int)id, out message);
        Category = category;
        if (category == null)
        {
            ErrorMessage = "Category not found!";
            return RedirectToPage("./Index");
        }

        _categoryRepository.Delete((int)id, out message);

        if (!string.IsNullOrEmpty(message))
        {
            ErrorMessage = message;
            return Page();
        }

        return RedirectToPage("./Index");
    }
}