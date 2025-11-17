namespace Adhesive.Models;

/// <summary>
/// Bill of Materials: defines the components and quantities for a finished product
/// </summary>
public class BOM
{
    public int Id { get; set; }
    public string BOMNo { get; set; } = null!;
    public int FinishedItemId { get; set; }
    public string? Description { get; set; }
    public int? Revision { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    
    public int CompanyId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual Item? FinishedItem { get; set; }
    public virtual Company? Company { get; set; }
    public virtual ICollection<BOMLine> Lines { get; set; } = new List<BOMLine>();
}
