using Ecom.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Repos.Implementations
{
    //ctrl + . 
    public class BrandRepository : IBrandRepository
    {
        private readonly ApplicationDbContext _context;
        public BrandRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddBrand(Brand brand)
        {
            _context.Brands.Add(brand);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBrand(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand != null)
            {
                _context.Brands.Remove(brand);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Brand>> GetAllBrands()
        {
            return await _context.Brands.ToListAsync();
        }

        public async Task<Brand?> GetBrandById(int id)
        {
            return await _context.Brands
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateBrand(Brand brand)
        {
            var existingBrand = await _context.Brands.FindAsync(brand.Id);
            if (existingBrand == null)  return;
            existingBrand.BrandName = brand.BrandName;
            existingBrand.Logo = brand.Logo;
            _context.Brands.Update(existingBrand);
            await _context.SaveChangesAsync();

        }
    }
}
