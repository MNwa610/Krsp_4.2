using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagementSystem.Data;
using ProductionManagementSystem.Models;

namespace ProductionManagementSystem.Controllers.API
{
    [Route("api/orders")]
    [ApiController]
    public class WorkOrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WorkOrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/orders?status=active&date=today
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkOrder>>> GetWorkOrders(
            [FromQuery] string? status,
            [FromQuery] string? date)
        {
            var query = _context.WorkOrders
                .Include(wo => wo.Product)
                .Include(wo => wo.ProductionLine)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                if (status.ToLower() == "active")
                {
                    query = query.Where(wo => wo.Status == "InProgress" || wo.Status == "Pending");
                }
                else
                {
                    query = query.Where(wo => wo.Status == status);
                }
            }

            if (date?.ToLower() == "today")
            {
                var today = DateTime.Today;
                query = query.Where(wo => wo.StartDate.Date == today);
            }

            return await query.OrderBy(wo => wo.StartDate).ToListAsync();
        }

        // GET: api/orders/5/details
        [HttpGet("{id}/details")]
        public async Task<ActionResult<object>> GetOrderDetails(int id)
        {
            var order = await _context.WorkOrders
                .Include(wo => wo.Product)
                .ThenInclude(p => p.ProductMaterials)
                .ThenInclude(pm => pm.Material)
                .Include(wo => wo.ProductionLine)
                .FirstOrDefaultAsync(wo => wo.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            var materials = order.Product.ProductMaterials.Select(pm => new
            {
                MaterialName = pm.Material.Name,
                NeededPerUnit = pm.QuantityNeeded,
                TotalNeeded = pm.QuantityNeeded * order.Quantity,
                Available = pm.Material.Quantity,
                Unit = pm.Material.UnitOfMeasure,
                Sufficient = pm.Material.Quantity >= (pm.QuantityNeeded * order.Quantity)
            });

            return Ok(new
            {
                order.Id,
                ProductName = order.Product.Name,
                order.Quantity,
                order.StartDate,
                order.EstimatedEndDate,
                order.Status,
                order.Progress,
                ProductionLine = order.ProductionLine?.Name,
                Materials = materials,
                ProductionTime = CalculateProductionTime(order)
            });
        }

        // POST: api/orders
        [HttpPost]
        public async Task<ActionResult<WorkOrder>> PostWorkOrder([FromBody] WorkOrderDto dto)
        {
            var product = await _context.Products
                .Include(p => p.ProductMaterials)
                .ThenInclude(pm => pm.Material)
                .FirstOrDefaultAsync(p => p.Id == dto.ProductId);

            if (product == null)
            {
                return BadRequest("Product not found");
            }

            // Проверка наличия материалов
            foreach (var pm in product.ProductMaterials)
            {
                var requiredQuantity = pm.QuantityNeeded * dto.Quantity;
                if (pm.Material.Quantity < requiredQuantity)
                {
                    return BadRequest($"Insufficient material: {pm.Material.Name}. Required: {requiredQuantity}, Available: {pm.Material.Quantity}");
                }
            }

            ProductionLine? line = null;
            if (dto.LineId.HasValue)
            {
                line = await _context.ProductionLines.FindAsync(dto.LineId.Value);
                if (line == null)
                {
                    return BadRequest("Production line not found");
                }
            }

            var order = new WorkOrder
            {
                ProductId = dto.ProductId,
                ProductionLineId = dto.LineId,
                Quantity = dto.Quantity,
                StartDate = dto.StartDate ?? DateTime.Now,
                Status = "Pending"
            };

            // Расчет времени производства
            float efficiency = line?.EfficiencyFactor ?? 1.0f;
            int totalMinutes = (int)(product.ProductionTimePerUnit * dto.Quantity / efficiency);
            order.EstimatedEndDate = order.StartDate.AddMinutes(totalMinutes);

            _context.WorkOrders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrderDetails), new { id = order.Id }, order);
        }

        // PUT: api/orders/5/progress
        [HttpPut("{id}/progress")]
        public async Task<IActionResult> UpdateProgress(int id, [FromBody] ProgressUpdateDto dto)
        {
            var order = await _context.WorkOrders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            order.Progress = dto.Percent;

            if (dto.Percent >= 100)
            {
                order.Status = "Completed";
            }
            else if (order.Status == "Pending")
            {
                order.Status = "InProgress";
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/orders/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorkOrder(int id, WorkOrder order)
        {
            if (id != order.Id)
            {
                return BadRequest();
            }

            _context.Entry(order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WorkOrderExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/orders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var order = await _context.WorkOrders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            order.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool WorkOrderExists(int id)
        {
            return _context.WorkOrders.Any(e => e.Id == id);
        }

        private int CalculateProductionTime(WorkOrder order)
        {
            float efficiency = order.ProductionLine?.EfficiencyFactor ?? 1.0f;
            return (int)(order.Product.ProductionTimePerUnit * order.Quantity / efficiency);
        }
    }

    public class WorkOrderDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int? LineId { get; set; }
        public DateTime? StartDate { get; set; }
    }

    public class ProgressUpdateDto
    {
        public int Percent { get; set; }
    }
}