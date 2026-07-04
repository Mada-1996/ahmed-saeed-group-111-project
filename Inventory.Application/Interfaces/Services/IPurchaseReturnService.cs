
using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces.Services
{
    public interface IPurchaseReturnService
    {
        Task<PurchaseReturnResponseDto> CreateReturnAsync(PurchaseReturnCreateDto dto);
        Task<PurchaseReturnResponseDto?> GetReturnByIdAsync(int id);
        Task<IEnumerable<PurchaseReturnResponseDto>> GetAllReturnsAsync();
    }
}