using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.Tags;

public class Details : PageModel
{
    private readonly ITagRepository _tagRepository;

    public Details(ITagRepository tagRepository)
    {
        _tagRepository = tagRepository;
    }

    public Tag Tag { get; set; } = default!;

    public IActionResult OnGet(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var message = "";
        var tag = _tagRepository.GetTag(id ?? 0, out message);

        if (tag is not null || !string.IsNullOrEmpty(message))
        {
            Tag = tag;
            ModelState.Clear();
            ModelState.AddModelError(string.Empty, message);
            return Page();
        }

        return NotFound();
    }
}