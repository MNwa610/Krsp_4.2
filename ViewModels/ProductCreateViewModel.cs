using System.ComponentModel.DataAnnotations;

namespace ProductionManagementSystem.ViewModels
{
    public class ProductCreateViewModel
    {
        [Required]
        public string Name { get; set; }
        
        public string? Description { get; set; }
        
        public string? Category { get; set; }
        
        [Range(0, int.MaxValue)]
        public int MinimalStock { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int ProductionTimePerUnit { get; set; }
        
        public int[]? MaterialIds { get; set; }
        public decimal[]? MaterialQuantities { get; set; }
    }

    public class ProductEditViewModel
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        public string? Description { get; set; }
        
        public string? Category { get; set; }
        
        [Range(0, int.MaxValue)]
        public int MinimalStock { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int ProductionTimePerUnit { get; set; }
        
        public List<ProductionManagementSystem.Models.ProductMaterial> ProductMaterials { get; set; }
    }
}