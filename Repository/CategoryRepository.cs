using BusinessObject.Models;
using DataAccess;

namespace Repository;

public class CategoryRepository : ICategoryRepository
{
    private readonly CategoryDAO  categoryDAO;

    public CategoryRepository(CategoryDAO _categoryDAO)
    {
        categoryDAO = _categoryDAO;
    }

    public void Create(Category newCategory, out string message)
    => categoryDAO.Create(newCategory, out message);

    public void Update(int id, Category newCategory, out string message)
    => categoryDAO.Update(id, newCategory, out message);

    public void Delete(int id, out string message)
    => categoryDAO.Delete(id, out message);

    public List<Category> GetCategories(out string messsage)
    => categoryDAO.GetCategories(out messsage);

    public Category GetCategory(int id, out string message)
    => categoryDAO.GetCategory(id, out message);
}