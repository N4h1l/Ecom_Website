using Ecom.Models.DTOs;

namespace Ecom.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDTO>> GetAllCategories();
        Task<CategoryDTO?> GetCategoryById(int id);
        Task CreateCategory(CategoryDTO CategoryDTO);
        Task UpdateCategory(CategoryDTO CategoryDTO);
        Task DeleteCategory(int id);
    }
}
