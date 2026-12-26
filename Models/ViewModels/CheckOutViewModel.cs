using Ecom.Models.DTOs;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Ecom.Models.ViewModels
{
    public class CheckOutViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Phone number is required")]
        public string MobileNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; } = string.Empty;
        [Required]
        public PaymentMethods PaymentMethodId { get; set; }
        = PaymentMethods.COD;
        public bool IsPaid { get; set; } = false;

        //Chỉ hiển thị Cart, không bind Cart từ Request
        [BindNever]
        public CartDTO Cart { get; set; } = new();

    }
}
