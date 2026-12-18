using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MakeupStore.Models
{
    public class Order
    {
        [Key]
        public int OrderID { get; set; }

        public int? UserID { get; set; }
        public AppUser? User { get; set; }

        public int? ProductID { get; set; }
        public Product? Product { get; set; }

        [Column(TypeName = "nvarchar(200)")]
        public string ProductTitle { get; set; } = string.Empty;

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string CustomerName { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(20)")]
        public string Phone { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(300)")]
        public string Address { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(60)")]
        public string City { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(500)")]
        public string? Notes { get; set; }

        [Column(TypeName = "nvarchar(20)")]
        public string Status { get; set; } = "Pending";

        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}
