using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Ecom.Models
{
    [Table("Cart")]
    public class Cart
    {
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; }
        public bool IsDeleted { get; set; } = false;

        public ApplicationUser User { get; set; }
        public ICollection<CartDetails> CartDetails { get; set; }
        = new List<CartDetails>();
    }
}
