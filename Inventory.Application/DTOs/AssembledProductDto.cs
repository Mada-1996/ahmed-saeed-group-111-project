namespace Inventory.Application.DTOs
{
    public class AssembledProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int UnitId { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public List<BillOfMaterialsDto> BillOfMaterials { get; set; } = new();
    }

    public class BillOfMaterialsDto
    {
        public int Id { get; set; }
        public int RawProductId { get; set; }
        public string RawProductName { get; set; } = string.Empty;
        public decimal QuantityRequired { get; set; }
    }
}