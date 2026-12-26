using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Ecom.Models
{
    [Table("Category")]
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")] 
        [MaxLength(100)]
        public string CategoryName { get; set; }

    }
}
