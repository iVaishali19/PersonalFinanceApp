namespace Finance.Api.Models;

public class Transaction
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public string Type { get; set; } = "Expense"; // Income/Expense
    public decimal Amount { get; set; }

    public string Category { get; set; } = "General";
    public string Description { get; set; } = "";

    public DateTime Date { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

