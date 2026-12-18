using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MakeupStore.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Required(ErrorMessage = "Brand is required")]
        [Column(TypeName = "nvarchar(60)")]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product name is required")]
        [Display(Name = "Product Name")]
        [Column(TypeName = "nvarchar(100)")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        [Column(TypeName = "nvarchar(20)")]
        public string Category { get; set; } = "Lips";

        [StringLength(40)]
        [Column(TypeName = "nvarchar(40)")]
        public string? Shade { get; set; }

        [Range(1, 10000000, ErrorMessage = "Price must be greater than 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [StringLength(500)]
        [Column(TypeName = "nvarchar(500)")]
        public string? Description { get; set; }

        [Column(TypeName = "nvarchar(300)")]
        public string? ImagePath { get; set; }
    }
}
