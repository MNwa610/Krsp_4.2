using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagementSystem.Data;
using ProductionManagementSystem.Models;

namespace ProductionManagementSystem.Controllers.API
{
    [Route("api/lines")]
    [ApiController]
    public class ProductionLinesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductionLinesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/lines?available=true
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductionLine>>> GetProductionLines([FromQuery] bool? available)
        {
            var query = _context.ProductionLines.AsQueryable();

            if (available == true)
            {
                query = query.Where(pl => pl.Status == "Active" && pl.CurrentWorkOrderId == null);
            }

            return await query.ToListAsync();
        }

        // GET: api/lines/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductionLine>> GetProductionLine(int id)
        {
            var line = await _context.ProductionLines.FindAsync(id);

            if (line == null)
            {
                return NotFound();
            }

            return line;
        }

        // PUT: api/lines/5/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] StatusUpdateDto dto)
        {
            var line = await _context.ProductionLines.FindAsync(id);
            if (line == null)
            {
                return NotFound();
            }

            if (dto.Status != "Active" && dto.Status != "Stopped")
            {
                return BadRequest("Status must be 'Active' or 'Stopped'");
            }

            line.Status = dto.Status;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/lines/5/schedule
        [HttpGet("{id}/schedule")]
        public async Task<ActionResult<object>> GetSchedule(int id)
        {
            var line = await _context.ProductionLines
                .Include(pl => pl.WorkOrders)
                .ThenInclude(wo => wo.Product)
                .FirstOrDefaultAsync(pl => pl.Id == id);

            if (line == null)
            {
                return NotFound();
            }

            var schedule = line.WorkOrders
                .Where(wo => wo.Status != "Completed" && wo.Status != "Cancelled")
                .OrderBy(wo => wo.StartDate)
                .Select(wo => new
                {
                    wo.Id,
                    ProductName = wo.Product.Name,
                    wo.Quantity,
                    wo.StartDate,
                    wo.EstimatedEndDate,
                    wo.Status,
                    wo.Progress
                });

            return Ok(new
            {
                LineId = line.Id,
                LineName = line.Name,
                Status = line.Status,
                EfficiencyFactor = line.EfficiencyFactor,
                Schedule = schedule
            });
        }

        // PUT: api/lines/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProductionLine(int id, ProductionLine line)
        {
            if (id != line.Id)
            {
                return BadRequest();
            }

            _context.Entry(line).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductionLineExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/lines
        [HttpPost]
        public async Task<ActionResult<ProductionLine>> PostProductionLine(ProductionLine line)
        {
            _context.ProductionLines.Add(line);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductionLine), new { id = line.Id }, line);
        }

        // DELETE: api/lines/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductionLine(int id)
        {
            var line = await _context.ProductionLines.FindAsync(id);
            if (line == null)
            {
                return NotFound();
            }

            _context.ProductionLines.Remove(line);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductionLineExists(int id)
        {
            return _context.ProductionLines.Any(e => e.Id == id);
        }
    }

    public class StatusUpdateDto
    {
        public string Status { get; set; }
    }
}