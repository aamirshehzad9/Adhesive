namespace Adhesive.Models;

/// <summary>
/// Chart of Accounts: represents each account (Asset, Liability, Equity, Income, Expense, etc.)
/// </summary>
public class Account
{
    public int Id { get; set; }
    
    /// <summary>
    /// Unique account code (e.g., "1000", "2000", "4000")
    /// </summary>
    public string Code { get; set; } = null!;
    
    /// <summary>
    /// Account name (e.g., "Cash", "Accounts Receivable", "Sales Revenue")
    /// </summary>
    public string Name { get; set; } = null!;
    
    /// <summary>
    /// Account type: Asset, Liability, Equity, Income, Expense, Contra
    /// </summary>
    public string Type { get; set; } = null!;
    
    /// <summary>
    /// Sub-type for additional categorization
    /// </summary>
    public string? SubType { get; set; }
    
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    
    public int CompanyId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual Company? Company { get; set; }
    public virtual ICollection<JournalLine> JournalLines { get; set; } = new List<JournalLine>();
}
