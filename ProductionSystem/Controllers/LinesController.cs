using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;

namespace ProductionSystem.Controllers;

public class LinesController : Controller
{
    private readonly AppDbContext _db;

    public LinesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var lines = await _db.ProductionLines
            .Include(l => l.WorkOrders.Where(o => o.Status == "InProgress"))
                .ThenInclude(o => o.Product)
            .ToListAsync();
        return View(lines);
    }

    [HttpPost]
    public async Task<IActionResult> SetStatus(int id, string status)
    {
        var line = await _db.ProductionLines.FindAsync(id);
        if (line == null) return NotFound();
        line.Status = status;
        if (status == "Stopped") line.CurrentWorkOrderId = null;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> SetEfficiency(int id, float factor)
    {
        var line = await _db.ProductionLines.FindAsync(id);
        if (line == null) return NotFound();
        line.EfficiencyFactor = Math.Clamp(factor, 0.5f, 2.0f);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

[Route("api/lines")]
[ApiController]
public class LinesApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public LinesApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] bool available = false)
    {
        var query = _db.ProductionLines.AsQueryable();
        if (available)
            query = query.Where(l => l.Status == "Active" && l.CurrentWorkOrderId == null);
        return Ok(await query.ToListAsync());
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> SetStatus(int id, [FromBody] StatusDto dto)
    {
        var line = await _db.ProductionLines.FindAsync(id);
        if (line == null) return NotFound();
        line.Status = dto.Status;
        await _db.SaveChangesAsync();
        return Ok(line);
    }

    [HttpGet("{id}/schedule")]
    public async Task<IActionResult> GetSchedule(int id)
    {
        var orders = await _db.WorkOrders
            .Where(o => o.ProductionLineId == id && o.Status != "Cancelled")
            .Include(o => o.Product)
            .OrderBy(o => o.StartDate)
            .Select(o => new { o.Id, o.Product!.Name, o.Quantity, o.StartDate, o.EstimatedEndDate, o.Status })
            .ToListAsync();
        return Ok(orders);
    }
}

public record StatusDto(string Status);
