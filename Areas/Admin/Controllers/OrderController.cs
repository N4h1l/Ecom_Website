using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(OrderStatus? status, string? search)
        {
            var orders = await _orderService.GetAllOrders();

            if(status.HasValue)
            {
                orders = orders.Where(x => x.OrderStatus == status.Value)
                    .ToList();
            }

            if(!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                orders = orders.Where(x => x.Id.ToString().Contains(search)
                || ( x.ReceiverName != null && x.ReceiverName.Contains(search) )
                )
                    .ToList();
            }

            ViewBag.Status = status;
            ViewBag.Search = search;

            return View(orders);
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderById(id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(OrderStatusUpdateDTO model)
        {

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid order";
                //Anonymous obj giúp
                //Quay lại trang Details của Order có id = model.OrderId
                return RedirectToAction(nameof(Details),
                    new { id = model.OrderId });
            }
            try
            {
                await _orderService.UpdateOrderStatus(model);
                TempData["Success"] = "Order status updated";
            }
            catch (Exception e)
            {
                TempData["Error"] = e.Message;
            }

            return RedirectToAction
                (nameof(Details),
                new { id = model.OrderId }
                );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _orderService.DeleteOrder(id);
                TempData["Success"] = "Order deleted";
            }
            catch (Exception e)
            {
                TempData["Error"] = e.Message;
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
