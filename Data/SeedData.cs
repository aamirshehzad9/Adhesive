using Adhesive.Models;
using Microsoft.EntityFrameworkCore;

namespace Adhesive.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AdhesiveDbContext context)
    {
        // Ensure database is created
        await context.Database.MigrateAsync();

        // Only seed if data doesn't exist
        if (await context.Companies.AnyAsync())
        {
            return;
        }

        // Create default company
        var company = new Company
        {
            Code = "DEFAULT",
            Name = "Default Company"
        };

        await context.Companies.AddAsync(company);
        await context.SaveChangesAsync();

        // Create base chart of accounts
        var accounts = new List<Account>
        {
            // Asset accounts
            new Account
            {
                Code = "1000",
                Name = "Cash",
                Type = "Asset",
                SubType = "Current",
                CompanyId = company.Id,
                IsActive = true
            },
            new Account
            {
                Code = "1200",
                Name = "Accounts Receivable",
                Type = "Asset",
                SubType = "Current",
                CompanyId = company.Id,
                IsActive = true
            },
            new Account
            {
                Code = "1300",
                Name = "Inventory",
                Type = "Asset",
                SubType = "Current",
                CompanyId = company.Id,
                IsActive = true
            },

            // Liability accounts
            new Account
            {
                Code = "2000",
                Name = "Accounts Payable",
                Type = "Liability",
                SubType = "Current",
                CompanyId = company.Id,
                IsActive = true
            },

            // Equity accounts
            new Account
            {
                Code = "3000",
                Name = "Retained Earnings",
                Type = "Equity",
                CompanyId = company.Id,
                IsActive = true
            },

            // Income accounts
            new Account
            {
                Code = "4000",
                Name = "Sales Revenue",
                Type = "Income",
                CompanyId = company.Id,
                IsActive = true
            },
            new Account
            {
                Code = "4100",
                Name = "Sales Returns",
                Type = "Contra",
                SubType = "Income",
                CompanyId = company.Id,
                IsActive = true
            },

            // Expense accounts
            new Account
            {
                Code = "5000",
                Name = "Cost of Goods Sold",
                Type = "Expense",
                CompanyId = company.Id,
                IsActive = true
            },
            new Account
            {
                Code = "6000",
                Name = "Salaries & Wages",
                Type = "Expense",
                CompanyId = company.Id,
                IsActive = true
            },
            new Account
            {
                Code = "6100",
                Name = "Utilities",
                Type = "Expense",
                CompanyId = company.Id,
                IsActive = true
            }
        };

        await context.Accounts.AddRangeAsync(accounts);
        await context.SaveChangesAsync();

        // Create sample location
        var location = new Location
        {
            LocationCode = "WH-01",
            Name = "Main Warehouse",
            CompanyId = company.Id,
            IsActive = true
        };

        await context.Locations.AddAsync(location);
        await context.SaveChangesAsync();

        // Create sample items
        var items = new List<Item>
        {
            new Item
            {
                ItemCode = "ITEM-001",
                Description = "Product A",
                UnitOfMeasure = "Each",
                StandardCost = 100,
                SalesPrice = 150,
                CompanyId = company.Id,
                IsActive = true
            },
            new Item
            {
                ItemCode = "ITEM-002",
                Description = "Product B",
                UnitOfMeasure = "Each",
                StandardCost = 50,
                SalesPrice = 75,
                CompanyId = company.Id,
                IsActive = true
            }
        };

        await context.Items.AddRangeAsync(items);
        await context.SaveChangesAsync();

        // Create sample customers
        var customers = new List<Customer>
        {
            new Customer
            {
                CustomerCode = "CUST-001",
                Name = "Acme Corporation",
                Email = "contact@acme.com",
                Phone = "555-1234",
                Address = "123 Main Street",
                City = "New York",
                State = "NY",
                ZipCode = "10001",
                CreditLimit = 10000,
                CompanyId = company.Id,
                IsActive = true
            },
            new Customer
            {
                CustomerCode = "CUST-002",
                Name = "Tech Solutions Inc",
                Email = "sales@techsolutions.com",
                Phone = "555-5678",
                Address = "456 Oak Avenue",
                City = "Los Angeles",
                State = "CA",
                ZipCode = "90001",
                CreditLimit = 25000,
                CompanyId = company.Id,
                IsActive = true
            }
        };

        await context.Customers.AddRangeAsync(customers);
        await context.SaveChangesAsync();

        // Create sample suppliers
        var suppliers = new List<Supplier>
        {
            new Supplier
            {
                SupplierCode = "SUP-001",
                Name = "Global Supplies Ltd",
                Email = "orders@globalsupplies.com",
                Phone = "555-9999",
                Address = "789 Industrial Blvd",
                City = "Chicago",
                State = "IL",
                ZipCode = "60601",
                CompanyId = company.Id,
                IsActive = true
            }
        };

        await context.Suppliers.AddRangeAsync(suppliers);
        await context.SaveChangesAsync();

        // Create sample price list
        var priceList = new PriceList
        {
            Code = "STD",
            Name = "Standard Price List",
            EffectiveFrom = DateTime.UtcNow,
            CompanyId = company.Id,
            IsActive = true
        };

        await context.PriceLists.AddAsync(priceList);
        await context.SaveChangesAsync();

        // Create price rules
        var priceRules = new List<PriceRule>
        {
            new PriceRule
            {
                PriceListId = priceList.Id,
                ItemId = items[0].Id,
                Price = 150,
                MinQuantity = 1,
                MaxQuantity = null
            },
            new PriceRule
            {
                PriceListId = priceList.Id,
                ItemId = items[1].Id,
                Price = 75,
                MinQuantity = 1,
                MaxQuantity = null
            }
        };

        await context.PriceRules.AddRangeAsync(priceRules);
        await context.SaveChangesAsync();
    }
}
