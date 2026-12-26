using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Ecom.Models.DTOs
{
    //User
    public class CreateOrderDTO
    {
        [Required]
        public string ShippingAddress { get; set; }

        [Required]
        public string ReceiverName { get; set; }

        [Required]
        public string MobileNumber { get; set; }

        public PaymentMethods PaymentMethodId { get; set; }
        public bool IsPaid { get; set; } = false;
    }
    //Admin
    public class OrderStatusUpdateDTO
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public OrderStatus OrderStatus { get; set; }
    }

    public class OrderDetailDTO
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public string? Image { get; set; }
        [Precision(18, 3)]
        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        public decimal SubTotal => UnitPrice * Quantity;
    }
    public class OrderDTO
    {
        public int Id { get; set; }
        public string? ReceiverName { get; set; }
        public string? ShippingAddress { get; set; }
        public string? MobileNumber { get; set; }
        public PaymentMethods? PaymentMethod { get; set; }
        public DateTime OrderDate { get; set; }
        [Precision(18, 3)]
        public decimal TotalAmount { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public List<OrderDetailDTO> OrderDetails { get; set; } = new List<OrderDetailDTO>();
    }
}
