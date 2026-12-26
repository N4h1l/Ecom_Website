using Ecom.Models.DTOs;
using Ecom.Repos.Interfaces;
using Ecom.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IStockRepository _stockRepository;
        public ProductService(IProductRepository productRepository, IStockRepository stockRepository)
        {
            _productRepository = productRepository;
            _stockRepository = stockRepository;
        }
        //Sửa kèm theo AddProduct đồng thời khởi tạo obj ở cả 2 database 
        //Product và Stock nếu có thể (đảm bảo khởi tạo là transaction,
        //không đẻ Product khởi tạo được còn Stock không và ngược lại)
        public async Task CreateProduct(ProductCreateDTO productDTO)
        {
            var product = new Product
            {
                Name = productDTO.Name,
                Description = productDTO.Description,
                BrandId = productDTO.BrandId,
                CategoryId = productDTO.CategoryId,
                Price = productDTO.Price,
                Image = productDTO.Image,

            };
            await _productRepository.AddProduct(product);
            var stock = new Stock
            {
                ProductId = product.Id,
                Quantity = productDTO.StockQuantity
            };
            await _stockRepository.AddStock(stock);
        }
        //Consider soft delete do xóa sản phẩm đã từng xuất hiện trong
        //đơn hàng => lỗi truy vấn
        public async Task DeleteProduct(int id)
        {
            var product = await _productRepository
                .GetProductById(id);
            if (product == null) {
                return;
            }
            await _productRepository.DeleteProduct(id);
        }
        public async Task UpdateProduct(ProductUpdateDTO productDTO)
        {
            var product = await _productRepository
                .GetProductById(productDTO.Id);
            if (product == null) throw new Exception("Product not found");

            //Update
            product.Name = productDTO.Name;
            product.Description = productDTO.Description;
            product.BrandId = productDTO.BrandId;
            product.CategoryId = productDTO.CategoryId;
            product.Price = productDTO.Price;
            product.Image = productDTO.Image;

            await _productRepository.UpdateProduct(product);

            //Update stock
            var stock = await _stockRepository.GetStockByProductId(productDTO.Id);
            if (stock == null)
            {
                await _stockRepository.AddStock(
                    new Stock
                    {
                        ProductId = productDTO.Id,
                        Quantity = productDTO.StockQuantity
                    });
            }
            else
            {
                stock.Quantity = productDTO.StockQuantity;
                await _stockRepository.UpdateStock(stock);
            }
        }

        public async Task<List<ProductCardDTO>> GetAllProducts()
        {
            var products = await _productRepository.GetAllProducts();
            return products.Select(x => new ProductCardDTO
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                Image = x.Image,
                BrandName = x.Brand.BrandName
            }).ToList();

        }

        public async Task<ProductDTO?> GetProductById(int id)
        {
            var product = await _productRepository.GetProductById(id);
            if (product == null) return null;
            return new ProductDTO
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                BrandId = product.BrandId,
                Name = product.Name,
                Description = product.Description,
                Category = product.Category.CategoryName,
                Brand = product.Brand.BrandName,
                Image = product.Image,
                Price = product.Price,
                StockQuantity = product.Stock?.Quantity ?? 0,
                // null => qty = 0
            };

        }

        public async Task<ProductSearchResultDTO> SearchProducts
            (ProductSearchDTO searchDTO,
            PaginationDTO pagination)
        {
            if (searchDTO.MinPrice < 0 || searchDTO.MaxPrice < 0)
                throw new Exception("Price cannot < 0");
            if (searchDTO.MinPrice.HasValue &&
            searchDTO.MaxPrice.HasValue &&
            searchDTO.MinPrice > searchDTO.MaxPrice)
            {
                throw new Exception("Minimum price cannot exceed maximum price");
            }
            return await _productRepository.SearchProducts(searchDTO, pagination);
        }

        
    }
}
