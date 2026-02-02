using Finance.Api.Data;
using Finance.Api.DTOs;
using Finance.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Finance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public TransactionsController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.Parse(id!);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();
        var data = await _db.Transactions
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Date)
            .ToListAsync();

        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TransactionRequest request)
    {
        var userId = GetUserId();

        var tx = new Transaction
        {
            UserId = userId,
            Type = request.Type,
            Amount = request.Amount,
            Category = request.Category,
            Description = request.Description,
            Date = request.Date
        };

        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync();

        return Ok(tx);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TransactionRequest request)
    {
        var userId = GetUserId();
        var tx = await _db.Transactions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (tx == null) return NotFound();

        tx.Type = request.Type;
        tx.Amount = request.Amount;
        tx.Category = request.Category;
        tx.Description = request.Description;
        tx.Date = request.Date;

        await _db.SaveChangesAsync();
        return Ok(tx);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var tx = await _db.Transactions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (tx == null) return NotFound();

        _db.Transactions.Remove(tx);
        await _db.SaveChangesAsync();
        return Ok("Deleted");
    }
}
