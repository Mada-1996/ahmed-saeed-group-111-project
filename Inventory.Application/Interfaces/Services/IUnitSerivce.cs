using Inventory.Domain.Entities;

namespace Inventory.Application.Interfaces.Services
{
    public interface IUnitService
    {
        Task<IEnumerable<Unit>> GetAllUnitsAsync();
        Task<Unit?> GetUnitByIdAsync(int id);
        Task<Unit> CreateUnitAsync(Unit unit);
        Task UpdateUnitAsync(Unit unit);
        Task DeleteUnitAsync(int id);
        Task<bool> HasProductsAsync(int unitId);  // ✅ جديد
    }
}