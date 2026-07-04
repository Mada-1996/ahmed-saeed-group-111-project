using Inventory.Domain.Entities;

namespace Inventory.Application.Interfaces.Repositories
{
    public interface IBillOfMaterialsRepository : IRepository<BillOfMaterials>
    {
        Task<IEnumerable<BillOfMaterials>> GetAllWithIncludesAsync();
        Task<BillOfMaterials?> GetWithIncludesAsync(int id);
    }
}