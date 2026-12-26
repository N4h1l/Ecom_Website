using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Ecom.Models
{
    [Table("Product")]
    public class Product
    {
        //PK, FK 
        public int Id { get; set; }

        public int CategoryId { get; set; }
        public int BrandId { get; set; }

        //Other
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100)]
        public string Name { get; set; }

        public string? Image { get; set; }
        [Precision(18, 3)]
        public decimal Price { get; set; }
        public string? Description { get; set; }

        //Navigation properties 

        public Category Category { get; set; }
        public Brand Brand { get; set; }

        public List<OrderDetails> OrderDetails { get; set; }
        public List<CartDetails> CartDetails { get; set; }
        public Stock Stock { get; set; }

    }
}
