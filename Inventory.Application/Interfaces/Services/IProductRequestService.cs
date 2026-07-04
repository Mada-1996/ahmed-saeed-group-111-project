
using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces.Services
{
    public interface IProductRequestService
    {
        Task<ProductRequestResponseDto> CreateRequestAsync(ProductRequestCreateDto dto);
        Task<ProductRequestResponseDto?> GetRequestByIdAsync(int id);
        Task<IEnumerable<ProductRequestResponseDto>> GetAllRequestsAsync();
        Task<ProductRequestResponseDto> UpdateRequestStatusAsync(int id, string status);
    }
}