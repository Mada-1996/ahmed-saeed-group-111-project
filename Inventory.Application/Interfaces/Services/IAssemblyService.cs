using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces.Services
{
    public interface IAssemblyService
    {
        Task<AssemblyResponseDto> CreateAssemblyAsync(AssemblyCreateDto dto);
        Task<AssemblyResponseDto?> GetAssemblyByIdAsync(int id);
        Task<IEnumerable<AssemblyResponseDto>> GetAllAssembliesAsync();
    }
}