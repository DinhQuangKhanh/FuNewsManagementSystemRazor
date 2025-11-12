using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.Tags;

public class Edit : PageModel
{
    private readonly ITagRepository _tagRepository;

    public Edit(ITagRepository tagRepository)
    {
        _tagRepository = tagRepository;
    }

    [BindProperty] public Tag Tag { get; set; } = default!;

    public IActionResult OnGet(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var message = "";
        var tag = _tagRepository.GetTag(id ?? 0, out message);
        if (tag == null || !string.IsNullOrEmpty(message))
        {
            return NotFound();
        }

        Tag = tag;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var message = "";
        _tagRepository.Update(Tag.TagId, Tag, out message);
        if (!string.IsNullOrEmpty(message))
        {
            ModelState.Clear();
            ModelState.AddModelError(string.Empty, message);
            return Page();
        }

        return RedirectToPage("./Index");
    }
}