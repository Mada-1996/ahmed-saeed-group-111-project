using Inventory.Domain.Entities;

namespace Inventory.Application.Interfaces.Repositories
{
    public interface IWareHouseRepository : IRepository<WareHouse>
    {
        Task<IEnumerable<WareHouse>> GetAllActiveAsync();
    }
}