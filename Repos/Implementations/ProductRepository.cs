using Ecom.Models.DTOs;
using Ecom.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Repos.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Product>> GetAllProducts()
        {
            //Include Brand: phuc vu GetAllProducts() Service tra 
            //ve BrandName
            return await _context.Products
                .Include(x => x.Brand)
                .ToListAsync();
        }

        public async Task<List<Product>> GetProductByBrand(int brandId)
        {
            var productList = await _context.Products
                .Where(x => x.BrandId == brandId)
                .ToListAsync();
            return productList;
            
        }
        //Phuc vu ProductDTO hien thi Brand, Category va Stock
        public async Task<Product?> GetProductById(int id)
        {
            return await _context.Products
                .Include(x => x.Brand)
                .Include(x => x.Category)
                .Include(x => x.Stock)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Product>> GetProductByKeyword(string keyword)
        {
            keyword = keyword.Trim();
            return await _context.Products
                .Where(x => x.Name.Contains(keyword))
                .ToListAsync();
        }

        public async Task<List<Product>> GetProductsByCategory(int CategoryId)
        {
            return await _context.Products
                .Where(x => x.CategoryId == CategoryId)
                .ToListAsync();
        }

        public async Task<ProductSearchResultDTO> SearchProducts(ProductSearchDTO searchDTO, PaginationDTO pagination)
        {
            IQueryable<Product> query = _context.Products.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchDTO.Keyword))
            {
                string keyword = searchDTO.Keyword.Trim();

                query = query.Where(x => x.Name.Contains(keyword));
            }

            if (searchDTO.BrandId != null)
            {
                query = query.Where(x => x.BrandId == searchDTO.BrandId);
            }

            if (searchDTO.CategoryId != null)
            {
                query = query.Where(x => x.CategoryId == searchDTO.CategoryId);
            }

            if (searchDTO.MinPrice != null)
            {
                query = query.Where(
                    x => x.Price >= searchDTO.MinPrice.Value);
            }

            if (searchDTO.MaxPrice != null)
            {
                query = query.Where(
                    x => x.Price <= searchDTO.MaxPrice.Value);
            }

            if (searchDTO.SortBy != null)
            {
                query = searchDTO.SortBy switch
                {
                    SortBy.NameAscend => query.OrderBy(x => x.Name),
                    SortBy.NameDescend => query.OrderByDescending(x => x.Name),
                    SortBy.PriceAscend => query.OrderBy(x => x.Price),
                    SortBy.PriceDescend => query.OrderByDescending(x => x.Price),
                    _ => query
                };
            }

        //Pagination
        int totalItems = await query.CountAsync();
        int currentPage = Math.Max(1, pagination.CurrentPage);
        int pageSize = Math.Clamp( pagination.PageSize, 1,10);

        var products = await query.Skip((currentPage -1) * pageSize)
                .Take(pageSize)
                .Select(product => 
                new ProductCardDTO
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Image = product.Image,
                    BrandName = product.Brand.BrandName
                }
                ).ToListAsync();

            return new ProductSearchResultDTO
            {
                Products = products,
                Pagination = new PaginationDTO
                {
                    CurrentPage = currentPage,
                    PageSize = pageSize,
                    TotalItems = totalItems,

                }
            };
        }

        public async Task UpdateProduct(Product product)
        {
            var existingProduct = await _context.Products
                .FindAsync(product.Id);
            if (existingProduct == null) { return; }
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.BrandId = product.BrandId;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.Image = product.Image;
            _context.Products.Update(existingProduct);
            await _context.SaveChangesAsync();
        }
    }
}
