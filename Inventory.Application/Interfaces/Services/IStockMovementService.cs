using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces.Services
{
    public interface IStockMovementService
    {
        Task<IEnumerable<StockMovement>> GetAllMovementsAsync();
        Task<StockMovement?> GetMovementByIdAsync(int id);
        Task<IEnumerable<StockMovement>> GetMovementsByProductAsync(int productId);
        Task<IEnumerable<StockMovement>> GetMovementsByWarehouseAsync(int warehouseId);
        Task<IEnumerable<StockMovement>> GetMovementsByDateRangeAsync(DateTime from, DateTime to);
        Task<IEnumerable<StockMovement>> GetMovementsByTypeAsync(MovementType movementType);
        Task<StockMovement> RecordMovementAsync(StockMovement movement);
        Task<IEnumerable<ProductMovementReportDto>> GetMovementReportAsync(
            DateTime? fromDate,
            DateTime? toDate,
            int? productId,
            int? warehouseId);
    }
}