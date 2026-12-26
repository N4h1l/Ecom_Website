namespace Ecom.Models.DTOs
{

    public class ProductCardDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
        public string? BrandName { get; set; }
    }
    public class HomeDisplayDTO
    {
        public List<ProductCardDTO> Products { get; set; } = new();
        public List<CategoryDTO> Categories { get; set; } = new();
        public List<BrandDTO> Brands { get; set; } = new();
        public ProductSearchDTO Search { get; set; } = new();
        public PaginationDTO Pagination { get; set; } = new();
    }
}
