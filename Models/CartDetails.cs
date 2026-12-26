using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Ecom.Models
{
    [Table("CartDetail")]
    public class CartDetails
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public int CartId { get; set; }
        [Required]
        public int ProductId { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Precision(18, 3)]
        public decimal UnitPrice { get; set; }

        //Navigation Properties
        public Product Product { get; set; }

        public Cart Cart { get; set; }
    }
}
