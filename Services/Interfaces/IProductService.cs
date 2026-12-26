using Ecom.Models.DTOs;

namespace Ecom.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductCardDTO>> GetAllProducts();
        Task<ProductDTO?> GetProductById(int id);
        Task<ProductSearchResultDTO> SearchProducts
            (ProductSearchDTO searchDTO,
            PaginationDTO pagination);
        Task CreateProduct(ProductCreateDTO productDTO);
        Task UpdateProduct(ProductUpdateDTO productDTO);
        Task DeleteProduct(int id);
    }
}
