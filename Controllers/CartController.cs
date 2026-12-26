using Ecom.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ecom.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }
        // GET: Cart/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Challenge();
            var cart = await _cartService.GetUserCart(userId);
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(AddToCartDTO DTO)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid quantity";
                return RedirectToAction("Index","Home");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId)) return Challenge();
            try
            {
                await _cartService.AddToCart(userId, DTO);
                TempData["Success"] = "Product added successfully";
            }
            catch (Exception e)
            {
                TempData["Error"] = e.Message;
            }
            return RedirectToAction("Index", "Home");
        }


        // POST: Cart/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateCartItemDTO DTO)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid quantity";
                return RedirectToAction(nameof(Index));
            }
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Challenge();

            try
            {
                await _cartService.UpdateCartItem(userId, DTO);
                TempData["Success"] = "Cart updated successfully";
            }
            catch (Exception e)
            {
                TempData["Error"] = e.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Challenge();
            await _cartService.RemoveCartItem(userId, productId);
            TempData["Success"] = "Product removed from cart";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Challenge();
            await _cartService.ClearCart(userId);
            TempData["Success"] = "Cart cleared";
            return RedirectToAction(nameof(Index));
        }


    }
}
