using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MakeupStore.Models
{
    public class AppUser
    {
        [Key]
        public int UserID { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string FullName { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(150)")]
        public string Email { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(500)")]
        public string PasswordHash { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(20)")]
        public string Role { get; set; } = "User";
    }
}
