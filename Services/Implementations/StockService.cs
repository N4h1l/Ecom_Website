using Ecom.Models.DTOs;

namespace Ecom.Services.Implementations
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _stockRepository;
        public StockService(IStockRepository stockRepository)
        {
            _stockRepository = stockRepository;
        }
        public async Task<List<StockDTO>> GetAllStocks()
        {
            var stocks = await _stockRepository.GetAllStocks();
            return stocks.Select(
                x => new StockDTO
                {
                    StockId = x.Id,
                    ProductId = x.ProductId,
                    Name = x.Product.Name,
                    Quantity = x.Quantity
                }
                ).ToList();
        }

        public async Task<StockDTO?> GetStockByProductId(int productId)
        {
            var stock = await _stockRepository.GetStockByProductId(productId);
            if (stock == null) return null;
            return new StockDTO
            {
                StockId = stock.Id,
                ProductId = stock.ProductId,
                Name = stock.Product.Name,
                Quantity = stock.Quantity
            };
        }

        public async Task UpdateStock(ProductUpdateDTO DTO)
        {
            var stockToUpdate = await _stockRepository.GetStockByProductId(DTO.Id);
            if (stockToUpdate == null) return;

            stockToUpdate.Quantity = DTO.StockQuantity;
            await _stockRepository.UpdateStock(stockToUpdate);
        }
        //Fix tách riêng StockUpdateDTO ra khỏi ProductUpdateDTO
        public async Task UpdateStock(StockUpdateDTO DTO)
        {
            if (DTO.Quantity < 0)
            {
                throw new Exception( "Quantity cannot be negative.");
            }
              
            var stockToUpdate = await _stockRepository.GetStockByProductId(DTO.ProductId);
            if (stockToUpdate == null) throw new Exception("Stock not found.");

            stockToUpdate.Quantity = DTO.Quantity;
            await _stockRepository.UpdateStock(stockToUpdate);
        }
    }
}
