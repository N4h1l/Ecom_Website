using Ecom.Models.DTOs;

namespace Ecom.Repos.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllProducts();
        Task<List<Product>> GetProductsByCategory(int categoryId);
        Task<List<Product>> GetProductByBrand(int brandId);
        Task<List<Product>> GetProductByKeyword(string keyword);
        Task<Product?> GetProductById(int id);
        Task<ProductSearchResultDTO> SearchProducts(ProductSearchDTO searchResultDTO, PaginationDTO pagination);
        Task AddProduct(Product product);
        Task UpdateProduct(Product product);
        Task DeleteProduct(int id);
    }
}
