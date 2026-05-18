using Microsoft.EntityFrameworkCore;
using ProductionSystem.Models;

namespace ProductionSystem.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<ProductionLine> ProductionLines { get; set; }
    public DbSet<Material> Materials { get; set; }
    public DbSet<ProductMaterial> ProductMaterials { get; set; }
    public DbSet<WorkOrder> WorkOrders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductMaterial>()
            .HasKey(pm => new { pm.ProductId, pm.MaterialId });

        modelBuilder.Entity<ProductMaterial>()
            .HasOne(pm => pm.Product)
            .WithMany(p => p.ProductMaterials)
            .HasForeignKey(pm => pm.ProductId);

        modelBuilder.Entity<ProductMaterial>()
            .HasOne(pm => pm.Material)
            .WithMany(m => m.ProductMaterials)
            .HasForeignKey(pm => pm.MaterialId);

        modelBuilder.Entity<Material>().HasData(
            new Material { Id = 1, Name = "Сталь листовая", Quantity = 500, UnitOfMeasure = "кг", MinimalStock = 100 },
            new Material { Id = 2, Name = "Алюминий", Quantity = 80, UnitOfMeasure = "кг", MinimalStock = 100 },
            new Material { Id = 3, Name = "Пластик АБС", Quantity = 300, UnitOfMeasure = "кг", MinimalStock = 50 },
            new Material { Id = 4, Name = "Болты М8", Quantity = 2000, UnitOfMeasure = "шт", MinimalStock = 500 },
            new Material { Id = 5, Name = "Краска", Quantity = 15, UnitOfMeasure = "литр", MinimalStock = 20 }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1, Name = "Корпус электродвигателя",
                Description = "Литой корпус для промышленного электродвигателя",
                Category = "Корпуса", MinimalStock = 50, ProductionTimePerUnit = 120,
                Specifications = "{\"weight\":\"5kg\",\"material\":\"steel\"}"
            },
            new Product
            {
                Id = 2, Name = "Панель управления",
                Description = "Металлическая панель управления оборудованием",
                Category = "Панели", MinimalStock = 20, ProductionTimePerUnit = 45,
                Specifications = "{\"width\":\"400mm\",\"height\":\"300mm\"}"
            }
        );

        modelBuilder.Entity<ProductionLine>().HasData(
            new ProductionLine { Id = 1, Name = "Линия А", Status = "Active", EfficiencyFactor = 1.0f },
            new ProductionLine { Id = 2, Name = "Линия Б", Status = "Stopped", EfficiencyFactor = 1.2f },
            new ProductionLine { Id = 3, Name = "Линия В", Status = "Active", EfficiencyFactor = 0.8f }
        );

        modelBuilder.Entity<ProductMaterial>().HasData(
            new ProductMaterial { ProductId = 1, MaterialId = 1, QuantityNeeded = 5.0m },
            new ProductMaterial { ProductId = 1, MaterialId = 4, QuantityNeeded = 8 },
            new ProductMaterial { ProductId = 2, MaterialId = 1, QuantityNeeded = 2.0m },
            new ProductMaterial { ProductId = 2, MaterialId = 3, QuantityNeeded = 0.5m }
        );
    }
}
