using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProductionManagementSystem.Data;
using ProductionManagementSystem.Models;
using ProductionManagementSystem.ViewModels;

namespace ProductionManagementSystem.Controllers
{
    public class WorkOrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WorkOrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: WorkOrders
        public async Task<IActionResult> Index(string status)
        {
            var query = _context.WorkOrders
                .Include(w => w.Product)
                .Include(w => w.ProductionLine)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(w => w.Status == status);
            }

            ViewBag.CurrentStatus = status;
            return View(await query.OrderByDescending(w => w.StartDate).ToListAsync());
        }

        // GET: WorkOrders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var workOrder = await _context.WorkOrders
                .Include(w => w.Product)
                    .ThenInclude(p => p.ProductMaterials)
                    .ThenInclude(pm => pm.Material)
                .Include(w => w.ProductionLine)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (workOrder == null)
            {
                return NotFound();
            }

            return View(workOrder);
        }

        // GET: WorkOrders/Create
        public IActionResult Create()
        {
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name");
            ViewData["ProductionLineId"] = new SelectList(
                _context.ProductionLines.Where(pl => pl.Status == "Active"), 
                "Id", 
                "Name");
            
            return View();
        }

        // POST: WorkOrders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkOrderCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var product = await _context.Products
                    .Include(p => p.ProductMaterials)
                    .ThenInclude(pm => pm.Material)
                    .FirstOrDefaultAsync(p => p.Id == viewModel.ProductId);

                if (product == null)
                {
                    ModelState.AddModelError("", "Продукт не найден");
                    ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", viewModel.ProductId);
                    ViewData["ProductionLineId"] = new SelectList(
                        _context.ProductionLines.Where(pl => pl.Status == "Active"), 
                        "Id", 
                        "Name", 
                        viewModel.ProductionLineId);
                    return View(viewModel);
                }

                // Проверка материалов
                foreach (var pm in product.ProductMaterials)
                {
                    var requiredQuantity = pm.QuantityNeeded * viewModel.Quantity;
                    if (pm.Material.Quantity < requiredQuantity)
                    {
                        ModelState.AddModelError("", 
                            $"Недостаточно материала: {pm.Material.Name}. Требуется: {requiredQuantity}, Доступно: {pm.Material.Quantity}");
                    }
                }

                if (!ModelState.IsValid)
                {
                    ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", viewModel.ProductId);
                    ViewData["ProductionLineId"] = new SelectList(
                        _context.ProductionLines.Where(pl => pl.Status == "Active"), 
                        "Id", 
                        "Name", 
                        viewModel.ProductionLineId);
                    return View(viewModel);
                }

                ProductionLine? line = null;
                if (viewModel.ProductionLineId.HasValue)
                {
                    line = await _context.ProductionLines.FindAsync(viewModel.ProductionLineId.Value);
                }

                var workOrder = new WorkOrder
                {
                    ProductId = viewModel.ProductId,
                    ProductionLineId = viewModel.ProductionLineId,
                    Quantity = viewModel.Quantity,
                    StartDate = viewModel.StartDate,
                    Status = "Pending"
                };

                // Расчет времени производства
                float efficiency = line?.EfficiencyFactor ?? 1.0f;
                int totalMinutes = (int)(product.ProductionTimePerUnit * viewModel.Quantity / efficiency);
                workOrder.EstimatedEndDate = workOrder.StartDate.AddMinutes(totalMinutes);

                _context.Add(workOrder);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", viewModel.ProductId);
            ViewData["ProductionLineId"] = new SelectList(
                _context.ProductionLines.Where(pl => pl.Status == "Active"), 
                "Id", 
                "Name", 
                viewModel.ProductionLineId);
            return View(viewModel);
        }

        // POST: WorkOrders/Start/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Start(int id)
        {
            var workOrder = await _context.WorkOrders.FindAsync(id);
            if (workOrder == null)
            {
                return NotFound();
            }

            if (workOrder.Status == "Pending")
            {
                workOrder.Status = "InProgress";
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: WorkOrders/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var workOrder = await _context.WorkOrders.FindAsync(id);
            if (workOrder == null)
            {
                return NotFound();
            }

            workOrder.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: WorkOrders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var workOrder = await _context.WorkOrders
                .Include(w => w.Product)
                .Include(w => w.ProductionLine)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (workOrder == null)
            {
                return NotFound();
            }

            return View(workOrder);
        }

        // POST: WorkOrders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var workOrder = await _context.WorkOrders.FindAsync(id);
            if (workOrder != null)
            {
                _context.WorkOrders.Remove(workOrder);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}