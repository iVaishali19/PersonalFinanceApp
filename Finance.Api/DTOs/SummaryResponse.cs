namespace Finance.Api.DTOs;

public class SummaryResponse
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Savings => TotalIncome - TotalExpense;
}
