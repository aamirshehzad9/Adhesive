using Adhesive.Data;
using Adhesive.Models;
using Adhesive.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Adhesive.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JournalsController : ControllerBase
{
    private readonly JournalService _journalService;
    private readonly AdhesiveDbContext _context;
    private readonly ILogger<JournalsController> _logger;

    public JournalsController(JournalService journalService, AdhesiveDbContext context, ILogger<JournalsController> logger)
    {
        _journalService = journalService;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all journals for a company
    /// </summary>
    [HttpGet("company/{companyId}")]
    public async Task<ActionResult<IEnumerable<JournalResponse>>> GetJournals(int companyId)
    {
        var journals = await _context.Journals
            .Where(j => j.CompanyId == companyId)
            .Include(j => j.JournalLines)
            .ThenInclude(jl => jl.Account)
            .OrderByDescending(j => j.JournalDate)
            .ToListAsync();

        var response = journals.Select(j => new JournalResponse
        {
            JournalId = j.Id,
            JournalNo = j.JournalNo,
            JournalDate = j.JournalDate,
            Description = j.Description,
            Status = j.Status,
            Lines = j.JournalLines.Select(jl => new JournalLineResponse
            {
                LineId = jl.Id,
                AccountCode = jl.Account?.Code,
                AccountName = jl.Account?.Name,
                Debit = jl.Debit,
                Credit = jl.Credit,
                Narration = jl.Narration
            }).ToList()
        }).ToList();

        return Ok(response);
    }

    /// <summary>
    /// Get a single journal by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<JournalResponse>> GetJournal(int id)
    {
        var journal = await _context.Journals
            .Include(j => j.JournalLines)
            .ThenInclude(jl => jl.Account)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (journal == null)
        {
            return NotFound();
        }

        var response = new JournalResponse
        {
            JournalId = journal.Id,
            JournalNo = journal.JournalNo,
            JournalDate = journal.JournalDate,
            Description = journal.Description,
            Status = journal.Status,
            Lines = journal.JournalLines.Select(jl => new JournalLineResponse
            {
                LineId = jl.Id,
                AccountCode = jl.Account?.Code,
                AccountName = jl.Account?.Name,
                Debit = jl.Debit,
                Credit = jl.Credit,
                Narration = jl.Narration
            }).ToList()
        };

        return Ok(response);
    }

    /// <summary>
    /// Create a new journal entry
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<CreateJournalResponse>> CreateJournal(CreateJournalRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Validate request
        if (request.JournalLines == null || request.JournalLines.Count == 0)
        {
            return BadRequest("Journal must have at least one line");
        }

        try
        {
            // Create journal entity
            var journal = new Journal
            {
                JournalDate = request.JournalDate,
                Description = request.Description,
                CompanyId = request.CompanyId,
                Status = "Draft"
            };

            // Create journal lines and resolve account IDs
            var lines = new List<JournalLine>();
            foreach (var lineReq in request.JournalLines)
            {
                var account = await _context.Accounts
                    .FirstOrDefaultAsync(a => a.Code == lineReq.AccountCode && a.CompanyId == request.CompanyId);

                if (account == null)
                {
                    return BadRequest($"Account with code '{lineReq.AccountCode}' not found");
                }

                lines.Add(new JournalLine
                {
                    AccountId = account.Id,
                    Debit = lineReq.Debit,
                    Credit = lineReq.Credit,
                    Narration = lineReq.Narration
                });
            }

            // Use service to create journal with transaction
            var journalId = await _journalService.CreateJournalAsync(journal, lines);

            return CreatedAtAction(nameof(GetJournal), new { id = journalId }, 
                new CreateJournalResponse { JournalId = journalId });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex.Message);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating journal");
            return StatusCode(500, "An error occurred while creating the journal");
        }
    }
}

public class CreateJournalRequest
{
    public DateTime JournalDate { get; set; }
    public string? Description { get; set; }
    public int CompanyId { get; set; }
    public List<CreateJournalLineRequest> JournalLines { get; set; } = new();
}

public class CreateJournalLineRequest
{
    public string AccountCode { get; set; } = null!;
    public decimal Debit { get; set; } = 0;
    public decimal Credit { get; set; } = 0;
    public string? Narration { get; set; }
}

public class JournalResponse
{
    public int JournalId { get; set; }
    public string JournalNo { get; set; } = null!;
    public DateTime JournalDate { get; set; }
    public string? Description { get; set; }
    public string Status { get; set; } = null!;
    public List<JournalLineResponse> Lines { get; set; } = new();
}

public class JournalLineResponse
{
    public int LineId { get; set; }
    public string? AccountCode { get; set; }
    public string? AccountName { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string? Narration { get; set; }
}

public class CreateJournalResponse
{
    public int JournalId { get; set; }
}
