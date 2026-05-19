using System.ComponentModel.DataAnnotations;

namespace ProductionManagementSystem.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Название продукта обязательно")]
        public string Name { get; set; }
        
        public string? Description { get; set; }
        
        public string? Specifications { get; set; } // JSON format
        
        public string? Category { get; set; }
        
        [Range(0, int.MaxValue)]
        public int MinimalStock { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Время производства должно быть больше 0")]
        public int ProductionTimePerUnit { get; set; } // в минутах
        
        // Navigation properties
        public ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();
        public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
    }
}