using Ecom.Models.DTOs;
using Ecom.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Security.Claims;

namespace Ecom.Areas.User.Controllers
{
    [Area("User")]
    [Authorize(Roles = "User")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;
        public OrderController(IOrderService orderService, ICartService cartService, UserManager<ApplicationUser> userManager)
        {
            _orderService = orderService;
            _cartService = cartService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Challenge();
            var orders = await _orderService.GetUserOrders(userId);
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return Challenge();
            var cart = await _cartService.GetUserCart(userId);

            if(!cart.Items.Any())
            {
                TempData["Error"] = "Cart is empty";
                //RedirectToAction(Action, Controller);
                return RedirectToAction("Index", "Cart");
            }

            //tự động gán default phone number + address vào checkout forrm (nếu có thông tin từ profile người dùng) 
            var model = new CheckOutViewModel
            {
                Name = user.RealName,
                MobileNumber = user.PhoneNumber,
                Address = user.DefaultAddress,
                PaymentMethodId = PaymentMethods.COD,
                Cart = cart,
                IsPaid = false
                
            };
            return View(model);
        }
        //need implementation
        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Challenge();
            var order = await _orderService.GetUserOrderById(id, userId);
            if (order == null) return NotFound();
            return View(order);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return Challenge();

            var order = await _orderService
                .GetUserOrderById(id, userId);
            if (order == null) return NotFound();
            return View(order);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckOutViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            model.Cart = await _cartService.GetUserCart(userId);
            if (!model.Cart.Items.Any())
            {
                TempData["Error"] = "Cart is empty";
                return RedirectToAction("Index", "Cart");
            }
            if (!ModelState.IsValid) return View(model);
            try
            {
                
                var DTO = new CreateOrderDTO
                {
                    ReceiverName = model.Name,
                    MobileNumber = model.MobileNumber,
                    ShippingAddress = model.Address,
                    PaymentMethodId = model.PaymentMethodId,
                };
                if (DTO.PaymentMethodId == PaymentMethods.Online) DTO.IsPaid = true;
                var orderId = await _orderService.CreateOrder(userId, DTO);
                //Action: Confirmation, truyền tham số id vào URL của Confirmation
                return RedirectToAction(nameof(Confirmation), new {id = orderId});
            }
            catch (Exception e)
            {
                ModelState.AddModelError(string.Empty, e.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return Challenge();

            try
            {
                await _orderService.CancelOrder(id, userId);
                TempData["Success"] = "Order cancelled successfully";
            }
            catch (Exception e)
            {
                TempData["Error"] = e.Message;
            }
            return RedirectToAction(nameof(Details), new { id });

        }
    }
}
