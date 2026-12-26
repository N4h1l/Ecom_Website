using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecom.Models
{
    [Table("Brand")]
    public class Brand
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100)]
        public string BrandName { get; set; }
        public string? Logo { get; set; }
    }
}
