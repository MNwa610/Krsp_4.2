using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagementSystem.Data;

namespace ProductionManagementSystem.Controllers.API
{
    [Route("api/calculate")]
    [ApiController]
    public class CalculateController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CalculateController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: api/calculate/production
        [HttpPost("production")]
        public async Task<ActionResult<object>> CalculateProduction([FromBody] ProductionCalculationDto dto)
        {
            var product = await _context.Products
                .Include(p => p.ProductMaterials)
                .ThenInclude(pm => pm.Material)
                .FirstOrDefaultAsync(p => p.Id == dto.ProductId);

            if (product == null)
            {
                return NotFound("Product not found");
            }

            // Базовое время производства
            int baseTime = product.ProductionTimePerUnit * dto.Quantity;

            // Время с учетом эффективности
            var productionTimes = new List<object>();
            var lines = await _context.ProductionLines.ToListAsync();

            foreach (var line in lines)
            {
                int adjustedTime = (int)(baseTime / line.EfficiencyFactor);
                productionTimes.Add(new
                {
                    LineId = line.Id,
                    LineName = line.Name,
                    EfficiencyFactor = line.EfficiencyFactor,
                    ProductionTimeMinutes = adjustedTime,
                    ProductionTimeHours = Math.Round(adjustedTime / 60.0, 2),
                    Available = line.Status == "Active" && line.CurrentWorkOrderId == null
                });
            }

            // Проверка материалов
            var materialRequirements = product.ProductMaterials.Select(pm => new
            {
                MaterialName = pm.Material.Name,
                RequiredQuantity = pm.QuantityNeeded * dto.Quantity,
                AvailableQuantity = pm.Material.Quantity,
                Unit = pm.Material.UnitOfMeasure,
                Sufficient = pm.Material.Quantity >= (pm.QuantityNeeded * dto.Quantity),
                Shortage = Math.Max(0, (pm.QuantityNeeded * dto.Quantity) - pm.Material.Quantity)
            }).ToList();

            bool canProduce = materialRequirements.All(m => m.Sufficient);

            return Ok(new
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = dto.Quantity,
                BaseProductionTimeMinutes = baseTime,
                BaseProductionTimeHours = Math.Round(baseTime / 60.0, 2),
                ProductionLineOptions = productionTimes,
                MaterialRequirements = materialRequirements,
                CanProduce = canProduce
            });
        }
    }

    public class ProductionCalculationDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}