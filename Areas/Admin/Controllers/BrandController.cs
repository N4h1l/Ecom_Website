using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BrandController : Controller
    {
        private readonly IBrandService _brandService;
        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var brands = await _brandService.GetAllBrands();
            return View(brands);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new BrandDTO());
        }
        //model binding: chuyển dữ liệu từ HTTP req thành entity, object 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BrandDTO model)
        {
            if (!ModelState.IsValid)
                //trả về View hiển thị lỗi, ModelState được View sử dụng
                //để hiển thị lỗi qua asp-validation-for 
                return View(model);
            try
            {
                await _brandService.CreateBrand(model);
                TempData["Success"] = "Brand created successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var brandToEdit = await _brandService.GetBrandById(id);
            if (brandToEdit == null) return NotFound();
            return View(brandToEdit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BrandDTO model)
        {
            if (!ModelState.IsValid) return View(model);
            try
            {
                //UpdateBrand có sẵn get by id 
                await _brandService.UpdateBrand(model);
                TempData["Success"] = "Brand updated";
                return RedirectToAction(nameof(Index));

            }
            catch (Exception e)
            {
                // AddModelError("", e.Message): Báo lỗi validation form 
                //ngay trên View, không chuyển hướng như TempData. 
                //"": lỗi chung cho cả form
                ModelState.AddModelError("", e.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _brandService.DeleteBrand(id);
                TempData["Success"] = "brand deleted successfully";
            }
            catch (Exception e)
            {
                TempData["Error"] = e.Message;
                
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
