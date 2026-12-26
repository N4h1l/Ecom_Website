namespace Ecom.Repos.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartByUserId(string userId);
        Task AddItem(string userId, int productId, int qty);
        Task UpdateItemQuantity(string userId, int productId, int qty);
        Task RemoveItem(string userId, int productId);
        Task ClearCart(string userId);

    }
}
