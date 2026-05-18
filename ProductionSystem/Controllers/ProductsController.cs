using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;

namespace ProductionSystem.Controllers;

public class ProductsController : Controller
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? category, string? search)
    {
        var query = _db.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category == category);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search));

        ViewBag.Categories = await _db.Products.Select(p => p.Category).Distinct().ToListAsync();
        ViewBag.Category = category;
        ViewBag.Search = search;
        return View(await query.ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Materials = await _db.Materials.ToListAsync();
        return View(new Product());
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product model, int[] materialIds, decimal[] quantities)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Materials = await _db.Materials.ToListAsync();
            return View(model);
        }

        _db.Products.Add(model);
        await _db.SaveChangesAsync();

        for (int i = 0; i < materialIds.Length; i++)
        {
            if (quantities[i] > 0)
                _db.ProductMaterials.Add(new ProductMaterial
                {
                    ProductId = model.Id,
                    MaterialId = materialIds[i],
                    QuantityNeeded = quantities[i]
                });
        }
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _db.Products
            .Include(p => p.ProductMaterials)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return NotFound();
        ViewBag.Materials = await _db.Materials.ToListAsync();
        return View(product);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Product model, int[] materialIds, decimal[] quantities)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Materials = await _db.Materials.ToListAsync();
            return View(model);
        }

        _db.Products.Update(model);

        var existing = _db.ProductMaterials.Where(pm => pm.ProductId == model.Id);
        _db.ProductMaterials.RemoveRange(existing);

        for (int i = 0; i < materialIds.Length; i++)
        {
            if (quantities[i] > 0)
                _db.ProductMaterials.Add(new ProductMaterial
                {
                    ProductId = model.Id,
                    MaterialId = materialIds[i],
                    QuantityNeeded = quantities[i]
                });
        }
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

[Route("api/products")]
[ApiController]
public class ProductsApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? category)
    {
        var query = _db.Products.AsQueryable();
        if (!string.IsNullOrEmpty(category))
            query = query.Where(p => p.Category == category);
        return Ok(await query.ToListAsync());
    }

    [HttpGet("{id}/materials")]
    public async Task<IActionResult> GetMaterials(int id)
    {
        var mats = await _db.ProductMaterials
            .Where(pm => pm.ProductId == id)
            .Include(pm => pm.Material)
            .Select(pm => new { pm.Material!.Name, pm.Material.UnitOfMeasure, pm.QuantityNeeded })
            .ToListAsync();
        return Ok(mats);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateProductDto dto)
    {
        var p = new Product { Name = dto.Name, ProductionTimePerUnit = dto.ProdTime, Category = dto.Category };
        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        return Ok(p);
    }
}

public record CreateProductDto(string Name, int ProdTime, string Category);
