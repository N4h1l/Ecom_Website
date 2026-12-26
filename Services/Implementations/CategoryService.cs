using Ecom.Models.DTOs;

namespace Ecom.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task CreateCategory(CategoryDTO CategoryDTO)
        {
            var category = new Category
            {
                CategoryName = CategoryDTO.CategoryName
            };
            await _categoryRepository.AddCategory(category);
        }

        public async Task DeleteCategory(int id)
        {
            await _categoryRepository.DeleteCategory(id);
        }

        public async Task<List<CategoryDTO>> GetAllCategories()
        {
            var categories = await _categoryRepository.GetAllCategories();
            if (categories == null) return null;
            return categories.Select(
                x => new CategoryDTO
                {
                    Id = x.Id,
                    CategoryName = x.CategoryName,
                }
                ).ToList();
        }

        public async Task<CategoryDTO?> GetCategoryById(int id)
        {
            var category = await _categoryRepository.GetCategoryById(id);
            if (category == null) return null;
            return new CategoryDTO
            {
                Id = category.Id,
                CategoryName = category.CategoryName
            };
        }

        public async Task UpdateCategory(CategoryDTO CategoryDTO)
        {
            var categoryToUpdate = await _categoryRepository.GetCategoryById(CategoryDTO.Id);
            if (categoryToUpdate == null) throw new Exception("Category not found");
            categoryToUpdate.CategoryName = CategoryDTO.CategoryName;

            await _categoryRepository.UpdateCategory(categoryToUpdate);
        }
    }
}
