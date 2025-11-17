namespace Adhesive.Client.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}

public class Account
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}

public class CreateJournalRequest
{
    public DateTime JournalDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public List<CreateJournalLineRequest> JournalLines { get; set; } = new();
}

public class CreateJournalLineRequest
{
    public string AccountCode { get; set; } = string.Empty;
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string Narration { get; set; } = string.Empty;
}

public class JournalLineViewModel
{
    public int LineId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string Narration { get; set; } = string.Empty;
}
