namespace Ecom.Repos.Interfaces
{
    public interface IStockRepository
    {
        Task<Stock?> GetStockByProductId(int productId);
        Task<List<Stock>> GetAllStocks();
        Task UpdateStock(Stock stock);
        Task<bool> DecreaseStock(int productId, int quantityToSubtract);
        Task IncreaseStock(int productId, int quantityToAdd);
        Task AddStock(Stock stock);
    }
}
