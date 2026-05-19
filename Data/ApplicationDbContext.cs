using Microsoft.EntityFrameworkCore;
using ProductionManagementSystem.Models;

namespace ProductionManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductionLine> ProductionLines { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<ProductMaterial> ProductMaterials { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ProductMaterial - composite key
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

            // WorkOrder relationships
            modelBuilder.Entity<WorkOrder>()
                .HasOne(wo => wo.Product)
                .WithMany(p => p.WorkOrders)
                .HasForeignKey(wo => wo.ProductId);

            modelBuilder.Entity<WorkOrder>()
                .HasOne(wo => wo.ProductionLine)
                .WithMany(pl => pl.WorkOrders)
                .HasForeignKey(wo => wo.ProductionLineId)
                .OnDelete(DeleteBehavior.SetNull);

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Materials
            modelBuilder.Entity<Material>().HasData(
                new Material { Id = 1, Name = "Сталь", Quantity = 1000, UnitOfMeasure = "кг", MinimalStock = 200 },
                new Material { Id = 2, Name = "Пластик", Quantity = 500, UnitOfMeasure = "кг", MinimalStock = 100 },
                new Material { Id = 3, Name = "Краска", Quantity = 50, UnitOfMeasure = "литр", MinimalStock = 20 },
                new Material { Id = 4, Name = "Болты", Quantity = 5000, UnitOfMeasure = "шт", MinimalStock = 1000 }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Изделие A", Description = "Металлическая деталь", Category = "Металлоконструкции", MinimalStock = 10, ProductionTimePerUnit = 30 },
                new Product { Id = 2, Name = "Изделие B", Description = "Пластиковый корпус", Category = "Пластиковые изделия", MinimalStock = 20, ProductionTimePerUnit = 15 },
                new Product { Id = 3, Name = "Изделие C", Description = "Комплексное изделие", Category = "Сборка", MinimalStock = 5, ProductionTimePerUnit = 60 }
            );

            // Seed ProductMaterials
            modelBuilder.Entity<ProductMaterial>().HasData(
                new ProductMaterial { ProductId = 1, MaterialId = 1, QuantityNeeded = 5 },
                new ProductMaterial { ProductId = 1, MaterialId = 3, QuantityNeeded = 0.5m },
                new ProductMaterial { ProductId = 2, MaterialId = 2, QuantityNeeded = 2 },
                new ProductMaterial { ProductId = 3, MaterialId = 1, QuantityNeeded = 3 },
                new ProductMaterial { ProductId = 3, MaterialId = 2, QuantityNeeded = 1 },
                new ProductMaterial { ProductId = 3, MaterialId = 4, QuantityNeeded = 10 }
            );

            // Seed ProductionLines
            modelBuilder.Entity<ProductionLine>().HasData(
                new ProductionLine { Id = 1, Name = "Линия 1", Status = "Active", EfficiencyFactor = 1.0f },
                new ProductionLine { Id = 2, Name = "Линия 2", Status = "Stopped", EfficiencyFactor = 1.2f },
                new ProductionLine { Id = 3, Name = "Линия 3", Status = "Active", EfficiencyFactor = 0.8f }
            );
        }
    }
}