using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionSystem.Data;
using ProductionSystem.Models;

namespace ProductionSystem.Controllers;

public class OrdersController : Controller
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? status, bool today = false)
    {
        var query = _db.WorkOrders
            .Include(o => o.Product)
            .Include(o => o.ProductionLine)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(o => o.Status == status);
        if (today)
            query = query.Where(o => o.StartDate.Date == DateTime.Today);

        ViewBag.Status = status;
        ViewBag.Today = today;
        return View(await query.OrderByDescending(o => o.Id).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Products = await _db.Products.ToListAsync();
        ViewBag.Lines = await _db.ProductionLines.Where(l => l.Status == "Active").ToListAsync();
        return View(new WorkOrder { StartDate = DateTime.Now });
    }

    [HttpPost]
    public async Task<IActionResult> Create(WorkOrder model)
    {
        var product = await _db.Products.FindAsync(model.ProductId);
        if (product == null)
        {
            ModelState.AddModelError("", "Продукт не найден");
            ViewBag.Products = await _db.Products.ToListAsync();
            ViewBag.Lines = await _db.ProductionLines.Where(l => l.Status == "Active").ToListAsync();
            return View(model);
        }

        // проверка наличия материалов
        var materials = await _db.ProductMaterials
            .Where(pm => pm.ProductId == model.ProductId)
            .Include(pm => pm.Material)
            .ToListAsync();

        foreach (var pm in materials)
        {
            var needed = pm.QuantityNeeded * model.Quantity;
            if (pm.Material!.Quantity < needed)
            {
                ModelState.AddModelError("",
                    $"Недостаточно материала «{pm.Material.Name}»: нужно {needed}, есть {pm.Material.Quantity}");
            }
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Products = await _db.Products.ToListAsync();
            ViewBag.Lines = await _db.ProductionLines.Where(l => l.Status == "Active").ToListAsync();
            return View(model);
        }

        float efficiency = 1.0f;
        if (model.ProductionLineId.HasValue)
        {
            var line = await _db.ProductionLines.FindAsync(model.ProductionLineId.Value);
            if (line != null) efficiency = line.EfficiencyFactor;
        }

        var totalMinutes = (product.ProductionTimePerUnit * model.Quantity) / efficiency;
        model.EstimatedEndDate = model.StartDate.AddMinutes(totalMinutes);
        model.Status = "Pending";

        _db.WorkOrders.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Launch(int id)
    {
        var order = await _db.WorkOrders.FindAsync(id);
        if (order == null) return NotFound();
        order.Status = "InProgress";

        if (order.ProductionLineId.HasValue)
        {
            var line = await _db.ProductionLines.FindAsync(order.ProductionLineId.Value);
            if (line != null)
            {
                line.Status = "Active";
                line.CurrentWorkOrderId = id;
            }
        }
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = await _db.WorkOrders.FindAsync(id);
        if (order == null) return NotFound();
        order.Status = "Cancelled";

        if (order.ProductionLineId.HasValue)
        {
            var line = await _db.ProductionLines.FindAsync(order.ProductionLineId.Value);
            if (line != null && line.CurrentWorkOrderId == id)
                line.CurrentWorkOrderId = null;
        }
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _db.WorkOrders
            .Include(o => o.Product).ThenInclude(p => p!.ProductMaterials).ThenInclude(pm => pm.Material)
            .Include(o => o.ProductionLine)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return View(order);
    }
}

[Route("api/orders")]
[ApiController]
public class OrdersApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrdersApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? status, [FromQuery] string? date)
    {
        var query = _db.WorkOrders.Include(o => o.Product).AsQueryable();
        if (!string.IsNullOrEmpty(status) && status != "active")
            query = query.Where(o => o.Status == status);
        if (status == "active")
            query = query.Where(o => o.Status == "InProgress" || o.Status == "Pending");
        if (date == "today")
            query = query.Where(o => o.StartDate.Date == DateTime.Today);
        return Ok(await query.Select(o => new { o.Id, Product = o.Product!.Name, o.Quantity, o.Status, o.StartDate, o.EstimatedEndDate }).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateOrderDto dto)
    {
        var product = await _db.Products.FindAsync(dto.ProductId);
        if (product == null) return NotFound("Продукт не найден");

        float efficiency = 1.0f;
        if (dto.LineId.HasValue)
        {
            var line = await _db.ProductionLines.FindAsync(dto.LineId.Value);
            if (line != null) efficiency = line.EfficiencyFactor;
        }

        var now = DateTime.Now;
        var minutes = (product.ProductionTimePerUnit * dto.Quantity) / efficiency;
        var order = new WorkOrder
        {
            ProductId = dto.ProductId,
            ProductionLineId = dto.LineId,
            Quantity = dto.Quantity,
            StartDate = now,
            EstimatedEndDate = now.AddMinutes(minutes),
            Status = "Pending"
        };
        _db.WorkOrders.Add(order);
        await _db.SaveChangesAsync();
        return Ok(order);
    }

    [HttpGet("{id}/details")]
    public async Task<IActionResult> GetDetails(int id)
    {
        var order = await _db.WorkOrders
            .Include(o => o.Product)
            .Include(o => o.ProductionLine)
            .FirstOrDefaultAsync(o => o.Id == id);
        return order == null ? NotFound() : Ok(order);
    }
}

[Route("api/calculate")]
[ApiController]
public class CalculateApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public CalculateApiController(AppDbContext db) => _db = db;

    [HttpPost("production")]
    public async Task<IActionResult> Calculate([FromBody] CalcDto dto)
    {
        var product = await _db.Products.FindAsync(dto.ProductId);
        if (product == null) return NotFound();
        var totalMinutes = product.ProductionTimePerUnit * dto.Quantity;
        return Ok(new { totalMinutes, hours = totalMinutes / 60.0 });
    }
}

public record CreateOrderDto(int ProductId, int Quantity, int? LineId);
public record CalcDto(int ProductId, int Quantity);
