using Ecom.Models.DTOs;

namespace Ecom.Repos.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetOrderById(int id);
        Task<Order?> GetOrderById(int id, string userId);
        Task<List<Order>> GetOrderByUserId(string userId);
        Task<List<Order>> GetAllOrders();
        Task AddOrder(Order order);
        Task UpdateOrder(Order order);
        Task UpdateOrderStatus(int orderId, OrderStatus status);
        Task UpdatePaymentStatus(int orderId, bool isPaid);
        Task DeleteOrder(int orderId);


    }
}
