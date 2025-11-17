using Adhesive.Models;
using Adhesive.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Adhesive.Services;

/// <summary>
/// Service for managing journal entries with debit/credit balance validation
/// </summary>
public class JournalService
{
    private readonly AdhesiveDbContext _context;
    private readonly ILogger<JournalService> _logger;

    public JournalService(AdhesiveDbContext context, ILogger<JournalService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Creates a journal entry with its lines, ensuring debit/credit balance.
    /// </summary>
    /// <param name="journal">The journal header</param>
    /// <param name="lines">The journal lines (debits and credits)</param>
    /// <returns>The inserted journal ID</returns>
    /// <exception cref="InvalidOperationException">Thrown when debits do not equal credits</exception>
    public async Task<int> CreateJournalAsync(Journal journal, IEnumerable<JournalLine> lines)
    {
        var linesList = lines.ToList();

        // Validate balance
        var totalDebit = linesList.Sum(l => l.Debit);
        var totalCredit = linesList.Sum(l => l.Credit);

        if (totalDebit != totalCredit)
        {
            var message = $"Journal unbalanced. Total Debit: {totalDebit}, Total Credit: {totalCredit}";
            _logger.LogWarning(message);
            throw new InvalidOperationException(message);
        }

        // Start transaction
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // Generate sequential journal number if not provided
            if (string.IsNullOrWhiteSpace(journal.JournalNo))
            {
                var lastJournal = await _context.Journals
                    .Where(j => j.CompanyId == journal.CompanyId)
                    .OrderByDescending(j => j.Id)
                    .FirstOrDefaultAsync();

                int nextNumber = (lastJournal?.Id ?? 0) + 1;
                journal.JournalNo = $"JNL-{journal.JournalDate:yyyyMMdd}-{nextNumber:D6}";
            }

            // Add journal
            _context.Journals.Add(journal);
            await _context.SaveChangesAsync();

            // Add lines
            foreach (var line in linesList)
            {
                line.JournalId = journal.Id;
            }
            _context.JournalLines.AddRange(linesList);
            await _context.SaveChangesAsync();

            // Commit transaction
            await transaction.CommitAsync();

            _logger.LogInformation($"Journal {journal.JournalNo} created successfully with ID {journal.Id}");
            return journal.Id;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error creating journal");
            throw;
        }
    }

    /// <summary>
    /// Retrieves a journal with all its lines
    /// </summary>
    public async Task<Journal?> GetJournalAsync(int journalId)
    {
        return await _context.Journals
            .Include(j => j.JournalLines)
            .ThenInclude(jl => jl.Account)
            .FirstOrDefaultAsync(j => j.Id == journalId);
    }

    /// <summary>
    /// Retrieves all journals for a company
    /// </summary>
    public async Task<List<Journal>> GetJournalsAsync(int companyId)
    {
        return await _context.Journals
            .Where(j => j.CompanyId == companyId)
            .Include(j => j.JournalLines)
            .OrderByDescending(j => j.JournalDate)
            .ToListAsync();
    }
}
