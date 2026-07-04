using Inventory.Domain.Entities;

namespace Inventory.Application.Interfaces.Repositories
{
    public interface IAssemblyRepository : IRepository<Assembly>
    {
        Task<IEnumerable<Assembly>> GetAllWithIncludesAsync();
        Task<Assembly?> GetWithIncludesAsync(int id);
    }
}