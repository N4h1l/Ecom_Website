using Ecom.Models.DTOs;

namespace Ecom.Services.Interfaces
{
    public interface IStockService
    {
        Task<StockDTO?> GetStockByProductId(int productId);
        Task<List<StockDTO>> GetAllStocks();
        Task UpdateStock(ProductUpdateDTO DTO);
        Task UpdateStock(StockUpdateDTO DTO);
    }
    
}
