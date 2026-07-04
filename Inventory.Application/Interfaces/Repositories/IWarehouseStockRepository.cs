// Inventory.Application/Interfaces/Repositories/IWareHouseStockRepository.cs
using Inventory.Domain.Entities;

namespace Inventory.Application.Interfaces.Repositories
{
    public interface IWareHouseStockRepository : IRepository<ProductWarehouseStock>
    {
        Task<bool> HasProductsInWareHouseAsync(int wareHouseId);
    }
}
