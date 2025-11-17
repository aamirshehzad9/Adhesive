namespace Adhesive.Models;

public class PriceRule
{
    public int Id { get; set; }
    public int PriceListId { get; set; }
    public int ItemId { get; set; }
    public decimal Price { get; set; }
    public int? MinQuantity { get; set; }
    public int? MaxQuantity { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual PriceList? PriceList { get; set; }
    public virtual Item? Item { get; set; }
}
