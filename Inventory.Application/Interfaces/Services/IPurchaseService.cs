using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces.Services
{
    public interface IPurchaseService
    {
        Task<PurchaseResponseDto> CreatePurchaseAsync(PurchaseCreateDto dto);
        Task<PurchaseResponseDto?> GetPurchaseByIdAsync(int id);
        Task<IEnumerable<PurchaseResponseDto>> GetAllPurchasesAsync();
    }
}