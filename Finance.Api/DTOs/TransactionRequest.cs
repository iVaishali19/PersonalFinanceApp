namespace Finance.Api.DTOs;

public class TransactionRequest
{
    public string Type { get; set; } = "Expense";
    public decimal Amount { get; set; }
    public string Category { get; set; } = "General";
    public string Description { get; set; } = "";
    public DateTime Date { get; set; }
}
