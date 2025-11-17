using Adhesive.Data;
using Adhesive.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Adhesive.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly AdhesiveDbContext _context;
    private readonly ILogger<AccountsController> _logger;

    public AccountsController(AdhesiveDbContext context, ILogger<AccountsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all accounts for a company
    /// </summary>
    [HttpGet("company/{companyId}")]
    public async Task<ActionResult<IEnumerable<Account>>> GetAccountsByCompany(int companyId)
    {
        var accounts = await _context.Accounts
            .Where(a => a.CompanyId == companyId && a.IsActive)
            .OrderBy(a => a.Code)
            .ToListAsync();

        return Ok(accounts);
    }

    /// <summary>
    /// Get a single account by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Account>> GetAccount(int id)
    {
        var account = await _context.Accounts.FindAsync(id);
        if (account == null)
        {
            return NotFound();
        }
        return Ok(account);
    }

    /// <summary>
    /// Create a new account
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Account>> CreateAccount(CreateAccountRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var account = new Account
        {
            Code = request.Code,
            Name = request.Name,
            Type = request.Type,
            SubType = request.SubType,
            Description = request.Description,
            CompanyId = request.CompanyId,
            IsActive = true
        };

        _context.Accounts.Add(account);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error creating account");
            return BadRequest("Account code must be unique within the company");
        }

        return CreatedAtAction(nameof(GetAccount), new { id = account.Id }, account);
    }

    /// <summary>
    /// Update an account
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAccount(int id, UpdateAccountRequest request)
    {
        var account = await _context.Accounts.FindAsync(id);
        if (account == null)
        {
            return NotFound();
        }

        account.Name = request.Name ?? account.Name;
        account.Type = request.Type ?? account.Type;
        account.SubType = request.SubType ?? account.SubType;
        account.Description = request.Description ?? account.Description;
        account.IsActive = request.IsActive ?? account.IsActive;
        account.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error updating account");
            return BadRequest("Error updating account");
        }

        return Ok(account);
    }

    /// <summary>
    /// Delete an account (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAccount(int id)
    {
        var account = await _context.Accounts.FindAsync(id);
        if (account == null)
        {
            return NotFound();
        }

        account.IsActive = false;
        account.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public class CreateAccountRequest
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Type { get; set; } = null!;
    public string? SubType { get; set; }
    public string? Description { get; set; }
    public int CompanyId { get; set; }
}

public class UpdateAccountRequest
{
    public string? Name { get; set; }
    public string? Type { get; set; }
    public string? SubType { get; set; }
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
}
