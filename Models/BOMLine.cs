namespace Adhesive.Models;

public class BOMLine
{
    public int Id { get; set; }
    public int BOMId { get; set; }
    public int ComponentItemId { get; set; }
    public decimal Quantity { get; set; }
    public int LineNumber { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual BOM? BOM { get; set; }
    public virtual Item? ComponentItem { get; set; }
}
