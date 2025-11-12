using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository;

namespace FuNewsRazor.Pages.Tags;

public class Index : PageModel
{
    private readonly ITagRepository _tagRepository;

    public Index(ITagRepository tagRepository)
    {
        _tagRepository = tagRepository;
    }

    public IList<Tag> Tag { get; set; } = default!;

    public void OnGet()
    {
        var message = "";
        Tag = _tagRepository.GetTags(out message);
    }
}