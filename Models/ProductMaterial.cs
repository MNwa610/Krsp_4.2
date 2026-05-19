using System.ComponentModel.DataAnnotations;

namespace ProductionManagementSystem.Models
{
    public class ProductMaterial
    {
        public int ProductId { get; set; }
        public Product Product { get; set; }
        
        public int MaterialId { get; set; }
        public Material Material { get; set; }
        
        [Range(0.01, double.MaxValue)]
        public decimal QuantityNeeded { get; set; }
    }
}