namespace Adhesive.Models;

public class InventoryBalance
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public int LocationId { get; set; }
    public decimal Quantity { get; set; } = 0;
    public decimal ReorderPoint { get; set; } = 0;
    public DateTime LastCountDate { get; set; }
    
    public int CompanyId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual Company? Company { get; set; }
    public virtual Item? Item { get; set; }
    public virtual Location? Location { get; set; }
}
