namespace Adhesive.Models;

public class Item
{
    public int Id { get; set; }
    public string ItemCode { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string? UnitOfMeasure { get; set; } = "Each";
    public decimal? StandardCost { get; set; }
    public decimal? SalesPrice { get; set; }
    public bool IsActive { get; set; } = true;
    
    public int CompanyId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual Company? Company { get; set; }
    public virtual ICollection<InventoryBalance> InventoryBalances { get; set; } = new List<InventoryBalance>();
    public virtual ICollection<SalesOrderLine> SalesOrderLines { get; set; } = new List<SalesOrderLine>();
    public virtual ICollection<BOMLine> BOMLines { get; set; } = new List<BOMLine>();
}
