using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class StockController : Controller
    {
        private readonly IStockService _stockService;
        public StockController(IStockService stockService)
        {
            _stockService = stockService;
        }

        public async Task<IActionResult> Index()
        {
            var stocks = await _stockService.GetAllStocks();
            return View(stocks);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var stock = await _stockService.GetStockByProductId(id);
            if (stock == null) return NotFound();
            return View(new StockUpdateDTO
            {
                ProductId = stock.ProductId,
                Quantity = stock.Quantity,
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StockUpdateDTO model)
        {
            if (!ModelState.IsValid)
            {
                var stock = await _stockService
                    .GetStockByProductId(model.ProductId);
                if (stock == null) return NotFound();
                ViewBag.ProductName = stock.Name;
                return View(model);
            }
            if (model.Quantity < 0)
            {
                ModelState.AddModelError(nameof(model.Quantity)
                    , "Quantity cannot be negative ");
            }
            try
            {
                await _stockService.UpdateStock(model);
                TempData["Success"] = "Stock Updated";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
                var stock = await _stockService .GetStockByProductId(model.ProductId);
                if (stock == null) return NotFound();
                ViewBag.ProductName = stock.Name;
                return View(model);
            }

        }

    }

}
