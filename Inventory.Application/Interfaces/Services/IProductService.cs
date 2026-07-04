using Inventory.Domain.Entities;

namespace Inventory.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<Product?> GetProductByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product> CreateProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
        Task<bool> ProductExistsAsync(int id);
        Task UpdateStockAsync(int productId, int warehouseId, decimal quantity, string operation);
        Task<decimal> GetStockByWarehouseAsync(int productId, int warehouseId);
        Task UpdateAssembledStockAsync(int assembledProductId, int warehouseId, decimal quantity, string operation);
    }
}