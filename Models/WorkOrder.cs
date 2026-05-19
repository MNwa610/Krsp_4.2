using System.ComponentModel.DataAnnotations;

namespace ProductionManagementSystem.Models
{
    public class WorkOrder
    {
        public int Id { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; }
        
        public int? ProductionLineId { get; set; }
        public ProductionLine? ProductionLine { get; set; }
        
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        
        public DateTime StartDate { get; set; }
        
        public DateTime EstimatedEndDate { get; set; }
        
        [Required]
        public string Status { get; set; } = "Pending"; // Pending/InProgress/Completed/Cancelled
        
        [Range(0, 100)]
        public int Progress { get; set; } = 0;
    }
}