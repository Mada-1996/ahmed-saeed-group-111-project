using Inventory.Domain.Entities;
using Inventory.Domain.Enums;

namespace Inventory.Application.Interfaces.Repositories
{
    public interface IStockMovementRepository : IRepository<StockMovement>
    {
        Task<StockMovement?> GetMovementByIdAsync(int id);
        Task<IEnumerable<StockMovement>> GetAllMovementsAsync();
        Task<IEnumerable<StockMovement>> GetMovementsByProductAsync(int productId);
        Task<IEnumerable<StockMovement>> GetMovementsByWarehouseAsync(int warehouseId);
        Task<IEnumerable<StockMovement>> GetMovementsByDateRangeAsync(DateTime from, DateTime to);
        Task<IEnumerable<StockMovement>> GetMovementsByTypeAsync(MovementType movementType);
        Task<IEnumerable<StockMovement>> GetMovementsWithIncludesAsync();
    }
}