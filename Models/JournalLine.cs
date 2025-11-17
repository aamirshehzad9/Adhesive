namespace Adhesive.Models;

/// <summary>
/// Each line in a journal entry (individual debit/credit)
/// </summary>
public class JournalLine
{
    public int Id { get; set; }
    public int JournalId { get; set; }
    public int AccountId { get; set; }
    
    /// <summary>
    /// Debit amount
    /// </summary>
    public decimal Debit { get; set; } = 0;
    
    /// <summary>
    /// Credit amount
    /// </summary>
    public decimal Credit { get; set; } = 0;
    
    public string? Narration { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual Journal? Journal { get; set; }
    public virtual Account? Account { get; set; }
}
