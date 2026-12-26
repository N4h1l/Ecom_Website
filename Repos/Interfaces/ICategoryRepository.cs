namespace Ecom.Repos.Interfaces
{
    public interface ICategoryRepository
    {
        Task AddCategory(Category category);
        Task UpdateCategory(Category category);
        Task DeleteCategory(int id);
        Task<Category?> GetCategoryById(int id);
        Task<List<Category>> GetAllCategories();
    }
}
