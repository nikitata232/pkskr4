using System.ComponentModel.DataAnnotations;

namespace ProductionSystem.Models;

public class ProductionLine
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = "";
    public string Status { get; set; } = "Stopped";
    public float EfficiencyFactor { get; set; } = 1.0f;
    public int? CurrentWorkOrderId { get; set; }

    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
