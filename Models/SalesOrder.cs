namespace Adhesive.Models;

public class SalesOrder
{
    public int Id { get; set; }
    public string OrderNo { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public int CustomerId { get; set; }
    public string? DeliveryAddress { get; set; }
    
    /// <summary>
    /// Status: Draft, Confirmed, PartiallyShipped, Shipped, Cancelled
    /// </summary>
    public string Status { get; set; } = "Draft";
    
    public decimal TotalAmount { get; set; } = 0;
    
    public int CompanyId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual Company? Company { get; set; }
    public virtual Customer? Customer { get; set; }
    public virtual ICollection<SalesOrderLine> Lines { get; set; } = new List<SalesOrderLine>();
}
