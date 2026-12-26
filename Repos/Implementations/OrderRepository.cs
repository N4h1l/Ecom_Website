using Ecom.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Repos.Implementations
{

    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;
        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddOrder(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
        }
        //Soft delete
        public async Task DeleteOrder(int orderId)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(x => x.Id == orderId);
            if (order == null || order.IsDeleted)
                return;

                order.IsDeleted = true;
                await _context.SaveChangesAsync();
            
        }
        //Lazy loading
        public async Task<List<Order>> GetAllOrders()
        {
            return await _context.Orders
                .Where(x =>  !x.IsDeleted)
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Product)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderById(int id)
        {
            return await _context.Orders
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }
        public async Task<Order?> GetOrderById(int id, string userId)
        {
            return await _context.Orders
                .Where(x => x.Id == id && x.UserId == userId && !x.IsDeleted)
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Order>> GetOrderByUserId(string userId)
        {
            return await _context.Orders
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .Include(x => x.OrderDetails)
            .ThenInclude(x => x.Product)
            .ToListAsync();
        }

        public async Task UpdateOrder(Order order)
        {
            var existingOrder = await _context.Orders.FindAsync(order.Id);
            if (existingOrder == null || existingOrder.IsDeleted) return;

            existingOrder.Name = order.Name;
            existingOrder.Address = order.Address;
            existingOrder.MobileNumber = order.MobileNumber;
            existingOrder.PaymentMethod = order.PaymentMethod;

            _context.Orders.Update(existingOrder);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateOrderStatus(int orderId, OrderStatus status)
        {
            var existingOrder = await _context.Orders.FindAsync(orderId);
            if (existingOrder == null || existingOrder.IsDeleted)
            {
                Console.WriteLine("Order not found or Deleted");
                return;
            }

            existingOrder.Status = status;

            _context.Orders.Update(existingOrder);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePaymentStatus(int orderId, bool isPaid)
        {
            var existingOrder = await _context.Orders.FindAsync(orderId);
            if (existingOrder == null || existingOrder.IsDeleted) 
            {
                Console.WriteLine("Order not found or Deleted");
                return;
            }
            existingOrder.IsPaid = isPaid;
            _context.Orders.Update(existingOrder);
            await _context.SaveChangesAsync();
        }
    }
}
