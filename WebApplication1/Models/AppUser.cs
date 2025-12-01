using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class AppUser
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string UserName { get; set; }

        [Required]
        [StringLength(100)]
        public string Password { get; set; } 

        public bool IsAdmin { get; set; }
    }
}
