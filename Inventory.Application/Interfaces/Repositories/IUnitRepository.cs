using Inventory.Domain.Entities;

namespace Inventory.Application.Interfaces.Repositories
{
    public interface IUnitRepository : IRepository<Unit>
    {
        Task<bool> HasProductsAsync(int unitId);  // ✅ جديد
    }
}