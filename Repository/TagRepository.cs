using BusinessObject.Models;
using DataAccess;

namespace Repository;

public class TagRepository : ITagRepository
{
    private TagDAO tagDAO;

    public TagRepository(TagDAO _tagDAO)
    {
        tagDAO = _tagDAO;
    }


    public void Create(Tag newsTag, out string message)
    => tagDAO.Create(newsTag, out message);

    public void Delete(int id, out string message)
    => tagDAO.Delete(id, out message);

    public Tag GetTag(int id, out string message)
    => tagDAO.GetTag(id, out message);

    public List<Tag> GetTags(out string message)
    => tagDAO.GetTags(out message);

    public void Update(int? id, Tag tagUpdate, out string message)
    => tagDAO.Update(id, tagUpdate, out message);
}