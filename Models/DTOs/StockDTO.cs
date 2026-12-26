namespace Ecom.Models.DTOs
{
    public class StockDTO
    {
        public int StockId { get; set; }
        public int ProductId { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
    }
    public class StockUpdateDTO
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
