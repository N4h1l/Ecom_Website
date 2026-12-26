using Ecom.Models.DTOs;

namespace Ecom.Services.Implementations
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _brandRepository;
        public BrandService(IBrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }

        public async Task CreateBrand(BrandDTO brandDTO)
        {
            var brand = new Brand
            {
                BrandName = brandDTO.BrandName,
                Logo = brandDTO.Logo
            };
            await _brandRepository.AddBrand(brand);
            
        }
        //Consider soft delete tương tự như Product 
        public async Task DeleteBrand(int id)
        {
            var brand = await _brandRepository.GetBrandById(id);
            if (brand == null)
            {
                return;
            }
            await _brandRepository.DeleteBrand(id);
        }

        public async Task<List<BrandDTO>> GetAllBrands()
        {
            var brands = await _brandRepository.GetAllBrands();
            return brands.Select
                (x => new BrandDTO
                {
                    Id = x.Id,
                    BrandName = x.BrandName,
                    Logo= x.Logo
                }
                ).ToList();
                
        }

        public async Task<BrandDTO?> GetBrandById(int id)
        {
           var brand = await _brandRepository.GetBrandById(id);
            if (brand == null) return null;

            return new BrandDTO
            {   
                Id = brand.Id,
                BrandName = brand.BrandName,
                Logo = brand.Logo
            };
        }

        public async Task UpdateBrand(BrandDTO brandDTO)
        {
            var brandToUpdate = await _brandRepository
                .GetBrandById(brandDTO.Id);
            if (brandToUpdate == null) throw new Exception("Brand not found");

            //Update
            brandToUpdate.BrandName = brandDTO.BrandName;
            brandToUpdate.Logo = brandDTO.Logo;

            await _brandRepository.UpdateBrand(brandToUpdate);
            
        }
    }
}
