using Ecom.Models.DTOs;

namespace Ecom.Services.Interfaces
{
    public interface IHomeService
    {
        Task<HomeDisplayDTO> GetHomeDisplay(ProductSearchDTO search,
            PaginationDTO pagination);
    }
}
