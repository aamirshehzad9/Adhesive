using Adhesive.Models;
using Microsoft.EntityFrameworkCore;

namespace Adhesive.Data;

public class AdhesiveDbContext : DbContext
{
    public AdhesiveDbContext(DbContextOptions<AdhesiveDbContext> options) : base(options)
    {
    }

    public DbSet<Company> Companies { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<Journal> Journals { get; set; }
    public DbSet<JournalLine> JournalLines { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Item> Items { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<InventoryBalance> InventoryBalances { get; set; }
    public DbSet<SalesOrder> SalesOrders { get; set; }
    public DbSet<SalesOrderLine> SalesOrderLines { get; set; }
    public DbSet<BOM> BOMs { get; set; }
    public DbSet<BOMLine> BOMLines { get; set; }
    public DbSet<WorkOrder> WorkOrders { get; set; }
    public DbSet<WIPTransaction> WIPTransactions { get; set; }
    public DbSet<PriceList> PriceLists { get; set; }
    public DbSet<PriceRule> PriceRules { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Company
        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
        });

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(255);
            entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId);
        });

        // Account
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
            entity.Property(e => e.SubType).HasMaxLength(50);
            entity.HasOne(e => e.Company).WithMany(c => c.Accounts).HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        // Journal
        modelBuilder.Entity<Journal>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CompanyId, e.JournalNo }).IsUnique();
            entity.Property(e => e.JournalNo).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50).HasDefaultValue("Draft");
            entity.HasOne(e => e.Company).WithMany(c => c.Journals).HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        // JournalLine
        modelBuilder.Entity<JournalLine>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Debit).HasPrecision(18, 2);
            entity.Property(e => e.Credit).HasPrecision(18, 2);
            entity.HasOne(e => e.Journal).WithMany(j => j.JournalLines).HasForeignKey(e => e.JournalId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Account).WithMany(a => a.JournalLines).HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.Restrict);
        });

        // Customer
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CompanyId, e.CustomerCode }).IsUnique();
            entity.Property(e => e.CustomerCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.CreditLimit).HasPrecision(18, 2);
            entity.HasOne(e => e.Company).WithMany(c => c.Customers).HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        // Supplier
        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CompanyId, e.SupplierCode }).IsUnique();
            entity.Property(e => e.SupplierCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.HasOne(e => e.Company).WithMany(c => c.Suppliers).HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        // Item
        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CompanyId, e.ItemCode }).IsUnique();
            entity.Property(e => e.ItemCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
            entity.Property(e => e.StandardCost).HasPrecision(18, 2);
            entity.Property(e => e.SalesPrice).HasPrecision(18, 2);
            entity.HasOne(e => e.Company).WithMany(c => c.Items).HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        // Location
        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CompanyId, e.LocationCode }).IsUnique();
            entity.Property(e => e.LocationCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.HasOne(e => e.Company).WithMany(c => c.Locations).HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        // InventoryBalance
        modelBuilder.Entity<InventoryBalance>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CompanyId, e.ItemId, e.LocationId }).IsUnique();
            entity.Property(e => e.Quantity).HasPrecision(18, 4);
            entity.Property(e => e.ReorderPoint).HasPrecision(18, 4);
            entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Item).WithMany(i => i.InventoryBalances).HasForeignKey(e => e.ItemId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Location).WithMany(l => l.InventoryBalances).HasForeignKey(e => e.LocationId).OnDelete(DeleteBehavior.Restrict);
        });

        // SalesOrder
        modelBuilder.Entity<SalesOrder>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CompanyId, e.OrderNo }).IsUnique();
            entity.Property(e => e.OrderNo).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50).HasDefaultValue("Draft");
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
            entity.HasOne(e => e.Company).WithMany(c => c.SalesOrders).HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Customer).WithMany(c => c.SalesOrders).HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Restrict);
        });

        // SalesOrderLine
        modelBuilder.Entity<SalesOrderLine>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Quantity).HasPrecision(18, 4);
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.LineAmount).HasPrecision(18, 2);
            entity.HasOne(e => e.SalesOrder).WithMany(s => s.Lines).HasForeignKey(e => e.SalesOrderId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Item).WithMany(i => i.SalesOrderLines).HasForeignKey(e => e.ItemId).OnDelete(DeleteBehavior.Restrict);
        });

        // BOM
        modelBuilder.Entity<BOM>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CompanyId, e.BOMNo }).IsUnique();
            entity.Property(e => e.BOMNo).IsRequired().HasMaxLength(50);
            entity.HasOne(e => e.Company).WithMany(c => c.BOMs).HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        // BOMLine
        modelBuilder.Entity<BOMLine>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Quantity).HasPrecision(18, 4);
            entity.HasOne(e => e.BOM).WithMany(b => b.Lines).HasForeignKey(e => e.BOMId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.ComponentItem).WithMany().HasForeignKey(e => e.ComponentItemId).OnDelete(DeleteBehavior.Restrict);
        });

        // WorkOrder
        modelBuilder.Entity<WorkOrder>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CompanyId, e.WorkOrderNo }).IsUnique();
            entity.Property(e => e.WorkOrderNo).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50).HasDefaultValue("Draft");
            entity.Property(e => e.Quantity).HasPrecision(18, 4);
            entity.HasOne(e => e.Company).WithMany(c => c.WorkOrders).HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        // WIPTransaction
        modelBuilder.Entity<WIPTransaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Quantity).HasPrecision(18, 4);
            entity.Property(e => e.Cost).HasPrecision(18, 2);
            entity.HasOne(e => e.WorkOrder).WithMany(w => w.WIPTransactions).HasForeignKey(e => e.WorkOrderId).OnDelete(DeleteBehavior.Cascade);
        });

        // PriceList
        modelBuilder.Entity<PriceList>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.HasOne(e => e.Company).WithMany(c => c.PriceLists).HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        // PriceRule
        modelBuilder.Entity<PriceRule>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.HasOne(e => e.PriceList).WithMany(p => p.PriceRules).HasForeignKey(e => e.PriceListId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
