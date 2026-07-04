using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces.Services
{
    public interface ISalesReturnService
    {
        Task<SalesReturnResponseDto> CreateReturnAsync(SalesReturnCreateDto dto);
        Task<SalesReturnResponseDto?> GetReturnByIdAsync(int id);
        Task<IEnumerable<SalesReturnResponseDto>> GetAllReturnsAsync();
    }
}