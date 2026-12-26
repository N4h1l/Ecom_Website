using Ecom.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using System.Security.Claims;

namespace Ecom.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICartService _cartService;
        public ProductController(IProductService productService, ICartService cartService)
        {
            _productService = productService;
            _cartService = cartService;
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            //return 404 not found 
            if (id <= 0) return NotFound();
            var product = await _productService.GetProductById(id);
            if (product == null) return NotFound();
            return View(product);
        }
        //Authorize: chỉ cho phép sử dụng chức năng sau đăng nhập
        //ValidateAntiForgeryToken: chống CSRF
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(AddToCartDTO DTO)
        {
            if(!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Details),
                    new {id = DTO.ProductId}
                    );
            }
            var product = await _productService.GetProductById(DTO.ProductId);
            if (product == null) return NotFound();
            if (DTO.Quantity > product.StockQuantity)
            {//Tempdata: truyền dữ liệu từ req này -> req tiếp theo
                TempData["Error"] = "Chosen quantity > Available quantity";
                return RedirectToAction(nameof(Details), new { id = DTO.ProductId });
            }
            //Tìm người dùng thông qua User ID (Dữ liệu nằm trong ClaimType)
            //Id, User Name,... sau xác thực được lưu trong Claims
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //Nếu người dùng chưa đăng nhập -> yêu cầu xác thực
            if (string.IsNullOrEmpty(userId)) return Challenge();

            await _cartService.AddToCart(userId, DTO);
            TempData["Sucess"] = "Product added successfully";
            return RedirectToAction(nameof(Details),
                new { id = DTO.ProductId });
        }
    }
}
