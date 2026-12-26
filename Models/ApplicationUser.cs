using Ecom.Data;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Ecom.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string RealName { get; set; }
        public string? DefaultAddress { get; set; }

        // Navigation Properties
        public List<Order> Orders { get; set; }

    }


}