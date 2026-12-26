using Ecom.Models.DTOs;
namespace Ecom.Services.Interfaces
{

    public interface IBrandService
    {

        Task<List<BrandDTO>> GetAllBrands();
        Task<BrandDTO?> GetBrandById(int id);
        Task CreateBrand(BrandDTO brandDTO);
        Task UpdateBrand(BrandDTO brandDTO);
        Task DeleteBrand(int id);
    }
}
