namespace Adhesive.Models;

/// <summary>
/// Work in Progress transaction for tracking labor, material, and overhead costs
/// </summary>
public class WIPTransaction
{
    public int Id { get; set; }
    public int WorkOrderId { get; set; }
    public DateTime TransactionDate { get; set; }
    
    /// <summary>
    /// Type: MaterialIssue, LaborPosting, OverheadPosting
    /// </summary>
    public string Type { get; set; } = null!;
    
    public decimal Quantity { get; set; } = 0;
    public decimal Cost { get; set; } = 0;
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual WorkOrder? WorkOrder { get; set; }
}
