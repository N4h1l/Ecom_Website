using Ecom.Models.DTOs;
using Humanizer;

namespace Ecom.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IStockRepository _stockRepository;
        public CartService(ICartRepository cartRepository, IStockRepository stockRepository)
        {
            _cartRepository = cartRepository;
            _stockRepository = stockRepository;
        }
        //Thêm 1 sản phẩm vào cart
        public async Task AddToCart(string userId, AddToCartDTO DTO)
        {
            if (string.IsNullOrEmpty(userId)) throw new ArgumentNullException("Invalid userId");
            if (DTO.Quantity <= 0 || DTO.Quantity > 100) throw new ArgumentException("Invalid Quantity");

            var stock = await _stockRepository.GetStockByProductId(DTO.ProductId);
            if (stock == null) throw new Exception("Product stock not found");

            //Lấy thông tin số lượng sản phẩm từ cart 
            var cart = await _cartRepository.GetCartByUserId(userId);
            var existingItem = cart?.CartDetails
                .FirstOrDefault(x => x.ProductId == DTO.ProductId);
            int currentQuantity = existingItem?.Quantity ?? 0;
            int newQuantity = currentQuantity + DTO.Quantity;
            if (newQuantity > stock.Quantity)
                throw new Exception($"Only {stock.Quantity} items available.");

            await _cartRepository.AddItem(
                userId,
                DTO.ProductId,
                DTO.Quantity
                );
        }

        public async Task<CartDTO> GetUserCart(string userId)
        {
            var cart = await _cartRepository.GetCartByUserId(userId);
            if (cart == null) return new CartDTO();

            return new CartDTO
            {
                Items = cart.CartDetails
                .Select(x => new CartItemDTO
                {
                    ProductId = x.ProductId,
                    ProductName = x.Product.Name,
                    UnitPrice = x.Product.Price,
                    Quantity = x.Quantity,
                    Image = x.Product.Image
                }
                ).ToList()
            };
        }

        public async Task RemoveCartItem(string userId, int productId)
        {
            await _cartRepository.RemoveItem(userId, productId);
        }

        public async Task ClearCart(string userId)
        {
            await _cartRepository.ClearCart(userId);
        }

        public async Task UpdateCartItem(string userId, UpdateCartItemDTO DTO)
        {
            if (DTO.Quantity <= 0) throw new ArgumentException("Invalid Quantity");
            var stock = await _stockRepository.GetStockByProductId(DTO.ProductId);
            if (stock == null) throw new Exception("Stock not found");
            if (DTO.Quantity > stock.Quantity)
            {
                throw new Exception("Not enough stock available");
            }
            await _cartRepository.UpdateItemQuantity(
                userId,
                DTO.ProductId,
                DTO.Quantity
                );

        }
    }
}
