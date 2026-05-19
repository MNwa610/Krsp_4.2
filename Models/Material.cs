using System.ComponentModel.DataAnnotations;

namespace ProductionManagementSystem.Models
{
    public class Material
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal Quantity { get; set; }
        
        [Required]
        public string UnitOfMeasure { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal MinimalStock { get; set; }
        
        // Navigation properties
        public ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();
        
        // Computed property
        public bool IsLowStock => Quantity <= MinimalStock;
    }
}