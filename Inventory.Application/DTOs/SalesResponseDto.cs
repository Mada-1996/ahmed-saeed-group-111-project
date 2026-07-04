using System;
using System.Collections.Generic;

namespace Inventory.Application.DTOs
{
    public class SalesResponseDto
    {
        public int Id { get; set; }
        public string SaleNumber { get; set; } = string.Empty;
        public DateTime SaleDate { get; set; }
        public string? CustomerName { get; set; }  
        public string? Notes { get; set; }         
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public List<SalesItemResponseDto> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }

    public class SalesItemResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}
