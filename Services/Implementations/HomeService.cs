using Ecom.Models.DTOs;

namespace Ecom.Services.Implementations
{
    //Tổng hợp dữ liệu từ các Service thay vì Repo 
    public class HomeService : IHomeService
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IBrandService _brandService;
        public HomeService(IProductService productService, ICategoryService categoryService, IBrandService brandService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _brandService = brandService;
        }

        public async Task<HomeDisplayDTO> GetHomeDisplay(ProductSearchDTO searchDTO, 
            PaginationDTO paginationDTO)
        {
            var productCards = await _productService.SearchProducts(searchDTO,paginationDTO);
            var categorylist = await _categoryService.GetAllCategories();
            var brandlist = await _brandService.GetAllBrands();

            return new HomeDisplayDTO
            {
                Products =  productCards.Products,
                Categories =  categorylist,
                Brands =  brandlist,
                Pagination = productCards.Pagination,
                Search = searchDTO
            };
        }
    }
}
