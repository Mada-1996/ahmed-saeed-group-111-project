using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Inventory.Application.DTOs
{
    public class ProductMovementReportDto
    {
        public DateTime MovementDate { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string MovementType { get; set; } = string.Empty;
        public string ActionName { get; set; } = string.Empty;
        public string WarehouseName { get; set; } = string.Empty;
    }
}
