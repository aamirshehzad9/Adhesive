using Adhesive.Data;
using Adhesive.Models;
using Adhesive.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Adhesive.Tests;

public class JournalServiceTests
{
    private AdhesiveDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AdhesiveDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AdhesiveDbContext(options);
    }

    private async Task<AdhesiveDbContext> SetupTestDataAsync()
    {
        var context = CreateInMemoryContext();

        // Create company
        var company = new Company
        {
            Code = "TEST",
            Name = "Test Company"
        };
        context.Companies.Add(company);
        await context.SaveChangesAsync();

        // Create accounts
        var accounts = new List<Account>
        {
            new Account
            {
                Code = "1000",
                Name = "Cash",
                Type = "Asset",
                CompanyId = company.Id,
                IsActive = true
            },
            new Account
            {
                Code = "4000",
                Name = "Sales Revenue",
                Type = "Income",
                CompanyId = company.Id,
                IsActive = true
            }
        };
        context.Accounts.AddRange(accounts);
        await context.SaveChangesAsync();

        return context;
    }

    [Fact]
    public async Task CreateJournalAsync_WithBalancedEntries_ShouldSucceed()
    {
        // Arrange
        var context = await SetupTestDataAsync();
        var mockLogger = new Mock<ILogger<JournalService>>();
        var service = new JournalService(context, mockLogger.Object);

        var journal = new Journal
        {
            JournalDate = DateTime.UtcNow,
            Description = "Test balanced journal",
            CompanyId = 1,
            Status = "Draft"
        };

        var account1 = await context.Accounts.FirstAsync(a => a.Code == "1000");
        var account2 = await context.Accounts.FirstAsync(a => a.Code == "4000");

        var lines = new List<JournalLine>
        {
            new JournalLine { AccountId = account1.Id, Debit = 1000, Credit = 0, Narration = "Debit" },
            new JournalLine { AccountId = account2.Id, Debit = 0, Credit = 1000, Narration = "Credit" }
        };

        // Act
        var journalId = await service.CreateJournalAsync(journal, lines);

        // Assert
        Assert.True(journalId > 0);
        var savedJournal = await context.Journals.Include(j => j.JournalLines).FirstAsync(j => j.Id == journalId);
        Assert.NotNull(savedJournal);
        Assert.Equal(2, savedJournal.JournalLines.Count);
        Assert.Equal(1000, savedJournal.JournalLines.Sum(l => l.Debit));
        Assert.Equal(1000, savedJournal.JournalLines.Sum(l => l.Credit));
    }

    [Fact]
    public async Task CreateJournalAsync_WithUnbalancedEntries_ShouldThrowException()
    {
        // Arrange
        var context = await SetupTestDataAsync();
        var mockLogger = new Mock<ILogger<JournalService>>();
        var service = new JournalService(context, mockLogger.Object);

        var journal = new Journal
        {
            JournalDate = DateTime.UtcNow,
            Description = "Test unbalanced journal",
            CompanyId = 1,
            Status = "Draft"
        };

        var account1 = await context.Accounts.FirstAsync(a => a.Code == "1000");
        var account2 = await context.Accounts.FirstAsync(a => a.Code == "4000");

        var lines = new List<JournalLine>
        {
            new JournalLine { AccountId = account1.Id, Debit = 1000, Credit = 0 },
            new JournalLine { AccountId = account2.Id, Debit = 0, Credit = 500 } // Unbalanced!
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateJournalAsync(journal, lines)
        );
        Assert.Contains("unbalanced", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateJournalAsync_ShouldPersistBothJournalAndLines()
    {
        // Arrange
        var context = await SetupTestDataAsync();
        var mockLogger = new Mock<ILogger<JournalService>>();
        var service = new JournalService(context, mockLogger.Object);

        var journal = new Journal
        {
            JournalDate = DateTime.UtcNow,
            Description = "Persistence test",
            CompanyId = 1,
            Status = "Draft"
        };

        var account1 = await context.Accounts.FirstAsync(a => a.Code == "1000");
        var account2 = await context.Accounts.FirstAsync(a => a.Code == "4000");

        var lines = new List<JournalLine>
        {
            new JournalLine { AccountId = account1.Id, Debit = 500, Credit = 0 },
            new JournalLine { AccountId = account2.Id, Debit = 0, Credit = 500 }
        };

        // Act
        var journalId = await service.CreateJournalAsync(journal, lines);

        // Assert - create a new context to ensure data was really persisted
        var newContext = CreateInMemoryContext();
        var persistedJournal = await newContext.Journals
            .Include(j => j.JournalLines)
            .FirstOrDefaultAsync(j => j.Id == journalId);

        Assert.NotNull(persistedJournal);
        Assert.NotNull(persistedJournal.JournalNo);
        Assert.Equal(2, persistedJournal.JournalLines.Count);
    }

    [Fact]
    public async Task CreateJournalAsync_ShouldGenerateJournalNo()
    {
        // Arrange
        var context = await SetupTestDataAsync();
        var mockLogger = new Mock<ILogger<JournalService>>();
        var service = new JournalService(context, mockLogger.Object);

        var journal = new Journal
        {
            JournalDate = new DateTime(2025, 1, 15),
            Description = "Auto-numbered journal",
            CompanyId = 1,
            JournalNo = "" // Empty JournalNo should be auto-generated
        };

        var account1 = await context.Accounts.FirstAsync(a => a.Code == "1000");
        var account2 = await context.Accounts.FirstAsync(a => a.Code == "4000");

        var lines = new List<JournalLine>
        {
            new JournalLine { AccountId = account1.Id, Debit = 100, Credit = 0 },
            new JournalLine { AccountId = account2.Id, Debit = 0, Credit = 100 }
        };

        // Act
        var journalId = await service.CreateJournalAsync(journal, lines);
        var savedJournal = await context.Journals.FirstAsync(j => j.Id == journalId);

        // Assert
        Assert.NotEmpty(savedJournal.JournalNo);
        Assert.Contains("JNL-20250115", savedJournal.JournalNo);
    }
}
