using Ecom.Models.DTOs;

namespace Ecom.Services.Interfaces
{
    public interface ICartService
    {
        Task<CartDTO> GetUserCart(string userId);
        Task AddToCart(string userId, AddToCartDTO DTO);
        Task UpdateCartItem(
            string userId, UpdateCartItemDTO DTO);
        Task RemoveCartItem(string userId, int productId);
        Task ClearCart(string userId);
    }
}
