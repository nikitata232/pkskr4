using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;

namespace ProductionSystem.Controllers;

public class MaterialsController : Controller
{
    private readonly AppDbContext _db;

    public MaterialsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(bool lowStock = false)
    {
        var query = _db.Materials.AsQueryable();
        if (lowStock)
            query = query.Where(m => m.Quantity <= m.MinimalStock);

        ViewBag.LowStock = lowStock;
        return View(await query.ToListAsync());
    }

    public IActionResult Create() => View(new Material());

    [HttpPost]
    public async Task<IActionResult> Create(Material model)
    {
        if (!ModelState.IsValid) return View(model);
        _db.Materials.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var m = await _db.Materials.FindAsync(id);
        if (m == null) return NotFound();
        return View(m);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Material model)
    {
        if (!ModelState.IsValid) return View(model);
        _db.Materials.Update(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Restock(int id, decimal amount)
    {
        var m = await _db.Materials.FindAsync(id);
        if (m == null) return NotFound();
        m.Quantity += amount;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

[Route("api/materials")]
[ApiController]
public class MaterialsApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public MaterialsApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] bool low_stock = false)
    {
        var query = _db.Materials.AsQueryable();
        if (low_stock)
            query = query.Where(m => m.Quantity <= m.MinimalStock);
        return Ok(await query.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateMaterialDto dto)
    {
        var m = new Material
        {
            Name = dto.Name,
            Quantity = dto.Quantity,
            UnitOfMeasure = dto.Unit,
            MinimalStock = dto.MinStock
        };
        _db.Materials.Add(m);
        await _db.SaveChangesAsync();
        return Ok(m);
    }

    [HttpPut("{id}/stock")]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] StockDto dto)
    {
        var m = await _db.Materials.FindAsync(id);
        if (m == null) return NotFound();
        m.Quantity = dto.Amount;
        await _db.SaveChangesAsync();
        return Ok(m);
    }
}

public record CreateMaterialDto(string Name, decimal Quantity, string Unit, decimal MinStock);
public record StockDto(decimal Amount);
