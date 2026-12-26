using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IBrandService _brandService;
        private readonly ICategoryService _categoryService;
        
        public ProductController(
        IProductService productService,
        IBrandService brandService,
        ICategoryService categoryService
         )
        {
           _productService = productService;
           _brandService = brandService;
           _categoryService = categoryService;
        }
        private async Task LoadOptions()
        {
            //Viewbag: kiểu dữ liệu dynamic được xác định trong quá trình chạy
            //Dữ liệu thuộc Viewbag chỉ có hiệu lực trong 1 req, redirect -> null
            ViewBag.Brands = await _brandService.GetAllBrands();
            ViewBag.Categories = await _categoryService.GetAllCategories();
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProducts();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadOptions();
            return View(new ProductCreateDTO());
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            var model = new ProductUpdateDTO
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                BrandId = product.BrandId,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                Image = product.Image,
                StockQuantity = product.StockQuantity
            };
            await LoadOptions();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateDTO model)
        {
            if (!ModelState.IsValid)
            {
                await LoadOptions();
                return View(model);
            }
            try
            {
                await _productService.CreateProduct(model);
                TempData["Success"] = "Product created successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
                await LoadOptions();
                return View(model);
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductUpdateDTO model)
        {
            if (!ModelState.IsValid)
            {
                await LoadOptions();
                return View(model);
            }
            try
            {
                await _productService.UpdateProduct(model);
                TempData["Success"] = "Product updated successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
                await LoadOptions();
                return View(model);
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _productService.DeleteProduct(id);
                TempData["Success"] = "Product deleted successfully";
            }
            catch (Exception e)
            {
                TempData["Error"] = e.Message;
            }
            return RedirectToAction(nameof(Index));
        }
        

    }
}
