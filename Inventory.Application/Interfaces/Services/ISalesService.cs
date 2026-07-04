using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces.Services
{
    public interface ISalesService
    {
        Task<SalesResponseDto> CreateSaleAsync(SalesCreateDto dto);
        Task<SalesResponseDto?> GetSaleByIdAsync(int id);
        Task<IEnumerable<SalesResponseDto>> GetAllSalesAsync();
    }
}