namespace Adhesive.Models;

public class WorkOrder
{
    public int Id { get; set; }
    public string WorkOrderNo { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public int ItemId { get; set; }
    public decimal Quantity { get; set; }
    
    /// <summary>
    /// Status: Draft, Released, InProgress, Completed, Cancelled
    /// </summary>
    public string Status { get; set; } = "Draft";
    
    public int CompanyId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual Company? Company { get; set; }
    public virtual Item? Item { get; set; }
    public virtual ICollection<WIPTransaction> WIPTransactions { get; set; } = new List<WIPTransaction>();
}
