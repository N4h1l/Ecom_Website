using Ecom.Models.DTOs;

namespace Ecom.Repos.Interfaces
{
    public interface IBrandRepository
    {
        Task AddBrand(Brand brand);
        Task UpdateBrand(Brand brand);
        Task DeleteBrand(int id);
        Task<Brand?> GetBrandById(int id);
        Task<List<Brand>> GetAllBrands();
    }
}
