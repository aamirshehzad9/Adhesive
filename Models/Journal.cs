namespace Adhesive.Models;

/// <summary>
/// Journal represents a batch of accounting transactions
/// </summary>
public class Journal
{
    public int Id { get; set; }
    public string JournalNo { get; set; } = null!;
    public DateTime JournalDate { get; set; }
    public string? Description { get; set; }
    
    /// <summary>
    /// Status: Draft, Posted, Cancelled
    /// </summary>
    public string Status { get; set; } = "Draft";
    
    public int CompanyId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual Company? Company { get; set; }
    public virtual ICollection<JournalLine> JournalLines { get; set; } = new List<JournalLine>();
}
