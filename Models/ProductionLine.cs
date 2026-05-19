using System.ComponentModel.DataAnnotations;

namespace ProductionManagementSystem.Models
{
    public class ProductionLine
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Required]
        public string Status { get; set; } = "Stopped"; // Active/Stopped
        
        [Range(0.5, 2.0)]
        public float EfficiencyFactor { get; set; } = 1.0f;
        
        public int? CurrentWorkOrderId { get; set; }
        
        // Navigation properties
        public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
    }
}