namespace Adhesive.Models;

public class Company
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
    public virtual ICollection<Journal> Journals { get; set; } = new List<Journal>();
    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public virtual ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
    public virtual ICollection<Item> Items { get; set; } = new List<Item>();
    public virtual ICollection<Location> Locations { get; set; } = new List<Location>();
    public virtual ICollection<SalesOrder> SalesOrders { get; set; } = new List<SalesOrder>();
    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
    public virtual ICollection<PriceList> PriceLists { get; set; } = new List<PriceList>();
    public virtual ICollection<BOM> BOMs { get; set; } = new List<BOM>();
}
