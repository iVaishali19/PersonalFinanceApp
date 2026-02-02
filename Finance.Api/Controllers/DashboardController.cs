using Finance.Api.Data;
using Finance.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Finance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.Parse(id!);
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary([FromQuery] int year, [FromQuery] int month)
    {
        var userId = GetUserId();

        var txs = await _db.Transactions
            .Where(x => x.UserId == userId && x.Date.Year == year && x.Date.Month == month)
            .ToListAsync();

        var income = txs.Where(x => x.Type == "Income").Sum(x => x.Amount);
        var expense = txs.Where(x => x.Type == "Expense").Sum(x => x.Amount);

        return Ok(new SummaryResponse
        {
            TotalIncome = income,
            TotalExpense = expense
        });
    }
}
