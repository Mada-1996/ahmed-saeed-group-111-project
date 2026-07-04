using Inventory.Domain.Entities;

namespace Inventory.Application.Interfaces.Repositories
{
    public interface IAssembledProductRepository : IRepository<AssembledProduct>
    {
        Task<AssembledProduct?> GetWithIncludesAsync(int id);
        Task<IEnumerable<AssembledProduct>> GetAllWithIncludesAsync();
    }
}