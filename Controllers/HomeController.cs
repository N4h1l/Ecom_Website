using Ecom.Models;
using Ecom.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Ecom.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHomeService _homeService;
        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }

        //FromQuery: lấy giá trị (các cặp key/value) từ query string của URL đưa vào 
        //tham số 
        [HttpGet]
        public async Task<IActionResult> Index(
            [FromQuery] ProductSearchDTO searchDTO,
            int page =1)
        {
            var pagination = new PaginationDTO
            {
                CurrentPage = page,
                PageSize = 8
            };
            try
            {
            var model = await _homeService.GetHomeDisplay(
                searchDTO,pagination);
                return View(model);
            }
            catch (Exception e)
            {
                ModelState.AddModelError(string.Empty, e.Message);
                var model = await _homeService.GetHomeDisplay(
                    new ProductSearchDTO(),
                    pagination
                    );
                model.Search = searchDTO;
                return View(model);
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }
        //cấm caching response, tránh rò rỉ dữ liệu 
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
