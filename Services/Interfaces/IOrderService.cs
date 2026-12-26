using Ecom.Models.DTOs;

namespace Ecom.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDTO?> GetOrderById(int id);
        Task<OrderDTO?> GetUserOrderById(int id,string userId);
        Task<List<OrderDTO>> GetUserOrders(string userId);
        Task<List<OrderDTO>> GetAllOrders();
        Task<int> CreateOrder(string userId, CreateOrderDTO DTO);
        Task CancelOrder(int orderId, string userId);
        Task UpdateOrderStatus(OrderStatusUpdateDTO DTO);
        Task DeleteOrder(int orderId);
    }
}
