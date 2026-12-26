
using System.ComponentModel.DataAnnotations;

namespace Ecom.Models.DTOs
{
    public class AddToCartDTO
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
    }
    public class UpdateCartItemDTO
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }
    }
    public class CartItemDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        //Expression-bodied member
        public decimal SubTotal => UnitPrice * Quantity;
        public string? Image { get; set; }

    }
    public class CartDTO
    {
        // avoid NullReferenceException by initializing an empty cart
        public List<CartItemDTO> Items { get; set; } = new();
        //lambda expression 
        public decimal TotalPrice => Items.Sum(item => item.SubTotal);
    }
}
