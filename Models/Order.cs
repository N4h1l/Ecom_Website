using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace Ecom.Models
{
    [Table("Order")]
    public class Order
    {
        // PK, FK
        public int Id { get; set; }
        [Required] public string UserId { get; set; }

        //UserInfo
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        public string MobileNumber { get; set; }
        [Required]
        public string Address { get; set; }

        //Other info
        public PaymentMethods? PaymentMethod { get; set; }
        public bool IsPaid { get; set; } = false;
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        [Precision(18,3)]
        public decimal TotalAmount { get; set; }

        //Navigation Properties
        public List<OrderDetails> OrderDetails { get; set; }
        public ApplicationUser User { get; set; }
        public OrderStatus Status { get; set; }

    }
}
