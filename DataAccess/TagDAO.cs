using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public class TagDAO
{
    private FunewsManagementContext _context;

    public TagDAO(FunewsManagementContext context)
    {
        _context = context;
    }

    public void Create(Tag newsTag, out string message)
    {
        message = "";
        if (newsTag == null)
        {
            message = "Tag is not create!";
            return;
        }

        if (IsExistTag(newsTag.TagName))
        {
            message = "Tag name is exist!";
            return;
        }

        _context.Tags.Add(newsTag);
        _context.SaveChanges();
    }

    public void Delete(int id, out string message)
    {
        message = "";
        if (id == 0)
        {
            message = "TagId is not exist!";
            return;
        }

        var tag = GetTag(id, out message);
        if (tag == null || !string.IsNullOrEmpty(message))
        {
            message = "Tag is not exist!";
            return;
        }

        _context.Tags.Remove(tag);
        _context.SaveChanges();
    }

    public Tag GetTag(int id, out string message)
    {
        message = "";
        if (id == 0)
        {
            message = "TagId is invalid";
        }

        var tag = _context.Tags.FirstOrDefault(x => x.TagId == id);
        if (tag == null)
        {
            message = "Tag is not exist!";
        }

        return tag;
    }

    public bool IsExistTag(string tagName)
    {
        return _context.Tags.FirstOrDefault(t => t.TagName == tagName) != null;
    }

    public List<Tag> GetTags(out string message)
    {
        message = "";
        var tags = _context.Tags.ToList();
        if (tags.Count == 0)
        {
            message = "The list tag is empty!";
        }

        return tags;
    }

    public void Update(int? id, Tag tagUpdate, out string message)
    {
        message = "";
        if (id == 0 || tagUpdate == null)
        {
            message = "Tag is not exist!";
            return;
        }

        if (tagUpdate != null)
        {
            var tag = _context.Tags.FirstOrDefault(x => x.TagId == id);
            if (tag == null)
            {
                message = "Tag not found";
                return;
            }

            if (IsExistTag(tagUpdate.TagName) && !tag.TagName.Equals(tagUpdate.TagName))
            {
                message = "Tag name is exist";
                return;
            }

            tag.TagName = tagUpdate.TagName;
            tag.Note = tagUpdate.Note;

            _context.Update(tag);
            _context.SaveChanges();
        }
    }
}