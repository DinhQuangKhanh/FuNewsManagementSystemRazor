using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Repository;

namespace FuNewsRazor.Pages.Categories;

public class Create : PageModel
{
    private readonly ICategoryRepository _categoryRepository;
    
    public Create(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }
    public IActionResult OnGet()
    {
        var message = "";
        ViewData["ParentCategoryId"] = new SelectList(_categoryRepository.GetCategories(out message), "CategoryId", "CategoryName");
        return Page();
    }
    
    [BindProperty]
    public Category Category { get; set; }
    
    public IActionResult OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        var message = "";

        _categoryRepository.Create(Category, out message);
        return RedirectToPage("./Index");
    }
}