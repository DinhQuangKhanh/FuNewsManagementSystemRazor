using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public class CategoryDAO
{
    private FunewsManagementContext _context;

    public CategoryDAO(FunewsManagementContext context)
    {
        _context = context;
    }

    public void Create(Category newCategory, out string message)
    {
        message = "";
        if (newCategory == null)
        {
            message = "Category is invalid!";
            return;
        }

        if (IsExitCategory(newCategory.CategoryName))
        {
            message = "Category Name is exits!";
            return;
        }

        _context.Categories.Add(newCategory);
        _context.SaveChanges();
    }

    public void Delete(int id, out string message)
    {
        message = "";
        var category = _context.Categories.FirstOrDefault(x => x.CategoryId == id);
        if (id == 0 || category == null)
        {
            message = "Category is not exist!";
            return;
        }

        if (IsExitCategoryInNewsArticle(id))
        {
            message = "Cannot delete category because there is an article in use.";
            return;
        }

        if (category != null)
        {
            category.IsActive = false;
            _context.Categories.Update(category);
            _context.SaveChanges();
        }
    }

    public List<Category> GetCategories(out string messsage)
    {
        messsage = "";
        List<Category> categories = _context.Categories.ToList();
        if (categories == null)
        {
            messsage = "The list of categories is empty!";
        }

        return categories;
    }

    public Category GetCategory(int id, out string message)
    {
        message = "";
        var category = _context.Categories.FirstOrDefault(x => x.CategoryId == id);
        if (id == 0)
        {
            message = "Category is not exits!";
        }

        return category;
    }

    public void Update(int id, Category newCategory, out string message)
    {
        message = "";
        if (id == 0)
        {
            message = "CategoryId is not exist!";
            return;
        }

        var category = _context.Categories.FirstOrDefault(x => x.CategoryId == id);
        if (category == null)
        {
            message = "Category is not exist!";
            return;
        }

        if (IsExitCategory(newCategory.CategoryName) && !newCategory.CategoryName.Equals(category.CategoryName))
        {
            message = "Category Name is exist!";
            return;
        }

        category.CategoryName = newCategory.CategoryName;
        category.ParentCategoryId = newCategory.ParentCategoryId;
        category.CategoryDesciption = newCategory.CategoryDesciption;
        category.IsActive = newCategory.IsActive;
        if (newCategory.IsActive == false)
        {
            _context.NewsArticles
                .Where(c => c.CategoryId == id)
                .ExecuteUpdate(setters => setters.SetProperty(c => c.NewsStatus, false));
        }

        _context.Categories.Update(category);
        _context.SaveChanges();
    }

    private bool IsExitCategory(string categoryName)
    {
        if (categoryName == null) return false;
        var category = _context.Categories.FirstOrDefault(x => x.CategoryName.Equals(categoryName));
        if (category == null) return false;
        return true;
    }

    private bool IsExitCategoryInNewsArticle(int categoryId)
    {
        return _context.NewsArticles.Any(x => x.CategoryId == categoryId);
    }
}