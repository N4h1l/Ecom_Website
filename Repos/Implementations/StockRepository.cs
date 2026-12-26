using Ecom.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Repos.Implementations
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDbContext _context;
        public StockRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Stock>> GetAllStocks()
        {
            return await _context.Stocks
                .Include(x => x.Product)
                .ToListAsync();
        }

        public async Task<Stock?> GetStockByProductId(int productId)
        {
          return await _context.Stocks.Include(x => x.Product)
                .FirstOrDefaultAsync(x => x.ProductId == productId);
        }

        public async Task AddStock(Stock stock)
        {
            _context.Stocks.Add(stock);
            await _context.SaveChangesAsync();
        }

        public async Task IncreaseStock(int productId, int quantityToAdd)
        {
            if (quantityToAdd <= 0) return;
            var productToUpdate = await _context.Stocks
                .FirstOrDefaultAsync(x => x.ProductId == productId);
            if (productToUpdate == null)
                throw new KeyNotFoundException("Stock not found");
            productToUpdate.Quantity += quantityToAdd;
            await _context.SaveChangesAsync();

        }

        public async Task<bool> DecreaseStock(int productId, int quantityToSubtract)
        {
            if (quantityToSubtract <= 0) throw new Exception("Quantity must > 0"); ;
            var changes = await _context.Stocks
                .Where(x => x.ProductId == productId
                    && x.Quantity >= quantityToSubtract)
                .ExecuteUpdateAsync(
                setter => setter.SetProperty(
                    x => x.Quantity,
                    x => x.Quantity - quantityToSubtract)
                );
            return changes > 0;
        }
        public async Task UpdateStock(Stock stock)
        {
            var existingStock = await _context.Stocks
                .FirstOrDefaultAsync(x => x.Id == stock.Id);
            if (existingStock == null) throw new Exception("Stock not found");
            existingStock.Quantity = stock.Quantity;
            await _context.SaveChangesAsync();
        }

    }
}
