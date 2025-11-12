using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.Tags;

public class Create : PageModel
{
    private readonly ITagRepository _tagRepository;

    public Create(ITagRepository tagRepository)
    {
        _tagRepository = tagRepository;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty] public Tag Tag { get; set; } = default!;

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var message = "";
        _tagRepository.Update((int)Tag.TagId, Tag, out message);
        if (!string.IsNullOrEmpty(message))
        {
            ModelState.Clear();
            ModelState.AddModelError(string.Empty, message);
            return Page();
        }

        return RedirectToPage("./Index");
    }
}