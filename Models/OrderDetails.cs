using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecom.Models
{
    public class OrderDetails
    {
        //PK,FK
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }


        // Navigation Properties
        public Order Order { get; set; }
        public Product Product { get; set; }
        // Other
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
        [Precision(18, 3)]
        public decimal UnitPrice { get; set; }
    }
}
