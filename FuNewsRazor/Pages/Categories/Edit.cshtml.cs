using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Repository;

namespace FuNewsRazor.Pages.Categories;

public class Edit : PageModel
{
    private readonly ICategoryRepository _categoryRepository;

    public Edit(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    [BindProperty]
    public Category Category { get; set; } = default!;

    public IActionResult OnGet(short? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var message = "";
        var category = _categoryRepository.GetCategory((int)id, out message);
        if (category == null)
        {
            return NotFound();
        }
        Category = category;
        ViewData["ParentCategoryId"] = new SelectList(_categoryRepository.GetCategories(out message), "CategoryId", "CategoryName");
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        var message = "";

        _categoryRepository.Update(Category.CategoryId, Category, out message);

        return RedirectToPage("./Index");
    }
}