using BusinessObject.Models;

namespace Repository;

public interface ITagRepository
{
    void Create(Tag newsTag, out string message);
    void Delete(int id, out string message);
    Tag GetTag(int id, out string message);
    List<Tag> GetTags(out string message);
    void Update(int? id, Tag tagUpdate, out string message);
}