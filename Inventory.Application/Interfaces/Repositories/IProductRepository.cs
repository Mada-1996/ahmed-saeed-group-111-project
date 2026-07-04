using Inventory.Domain.Entities;

namespace Inventory.Application.Interfaces.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetAllWithIncludesAsync();
        Task<IEnumerable<Product>> GetActiveProductsAsync();
        Task<Product?> GetByIdWithIncludesAsync(int id);
    }
}