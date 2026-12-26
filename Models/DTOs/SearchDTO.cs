namespace Ecom.Models.DTOs
{
    public class ProductSearchDTO
    {
        public string? Keyword { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public SortBy? SortBy { get; set; }
    }

    public class ProductSearchResultDTO
    {
        public List<ProductCardDTO> Products { get; set; }
            = new();
        public PaginationDTO Pagination { get; set; }
    }
}
