using System.ComponentModel.DataAnnotations;

namespace HostelAPI.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = null!;

        [Required]
        public string PasswordHash { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = null!; // Admin, Warden, Student

        public int? StudentId { get; set; }

        public Student? Student { get; set; }
    }
}
