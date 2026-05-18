using System.ComponentModel.DataAnnotations;

namespace ProductionSystem.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string? Specifications { get; set; }
    public string Category { get; set; } = "";
    public int MinimalStock { get; set; }
    public int ProductionTimePerUnit { get; set; }

    public ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
