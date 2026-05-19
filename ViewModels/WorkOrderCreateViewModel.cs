using System.ComponentModel.DataAnnotations;

namespace ProductionManagementSystem.ViewModels
{
    public class WorkOrderCreateViewModel
    {
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        
        public int? ProductionLineId { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; } = DateTime.Now;
    }
}