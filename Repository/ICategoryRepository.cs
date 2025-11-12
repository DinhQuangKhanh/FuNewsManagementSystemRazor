using BusinessObject.Models;

namespace Repository;

public interface ICategoryRepository
{
    void Create(Category newCategory, out string message);
    void Update(int id, Category newCategory, out string message);
    void Delete(int id, out string message);
    List<Category> GetCategories(out string messsage);
    Category GetCategory(int id, out string message);
}