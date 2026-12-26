using Ecom.Models.DTOs;
using Ecom.Repos.Interfaces;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;


namespace Ecom.Repos.Implementations
{
    public class CartRepository : ICartRepository
    {
        private readonly ApplicationDbContext _context;
        public CartRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task AddItem(string userId, int productId, int qty)
        {
            if (qty <= 0) throw new ArgumentException("Invalid quantity");
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == productId);
            if (product == null) throw new KeyNotFoundException("Product not found.");
            var cart = await GetCartByUserId(userId);
            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CartDetails = new List<CartDetails>()
                }; 
                _context.Carts.Add(cart);
            }
            //check whether product existed or not
            var existingProduct = cart.CartDetails
                .FirstOrDefault(x => x.ProductId == productId);

            if (existingProduct == null)
            {
                var newProduct = new CartDetails
                {
                    ProductId = productId,
                    Quantity = qty,
                    UnitPrice = product.Price
                };
                cart.CartDetails.Add(newProduct);
            }
            else existingProduct.Quantity += qty;

            await _context.SaveChangesAsync();
        }

        public async Task ClearCart(string userId)  
        {
            var cart = await GetCartByUserId(userId);
            if (cart == null) return;
            _context.CartDetails.RemoveRange(cart.CartDetails);
            await _context.SaveChangesAsync();
        }

        public async Task<Cart?> GetCartByUserId(string userId)
        {
            return await _context.Carts
                .Include(x => x.CartDetails)
                .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.UserId == userId 
                && !x.IsDeleted);

        }

        public async Task RemoveItem(string userId, int productId)
        {
            var cart = await GetCartByUserId(userId);
            
            if (cart == null) return;
            var productToDelete = cart.CartDetails
                .FirstOrDefault(x => x.ProductId == productId);

            if (productToDelete == null) return;
            _context.CartDetails.Remove(productToDelete);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateItemQuantity(string userId, int productId, int qty)
        {
            if (qty <= 0) throw new ArgumentException("Invalid quantity");
            var cart = await GetCartByUserId(userId);
            if (cart == null) throw new Exception("Cart not found");
            var itemToUpdate = cart.CartDetails
                .FirstOrDefault(x => x.ProductId == productId);
            if (itemToUpdate == null) throw new Exception("Product not found");
            itemToUpdate.Quantity = qty;
            await _context.SaveChangesAsync();
        }
    }
}
