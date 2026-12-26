using System.ComponentModel.DataAnnotations;

namespace HostelAPI.Models
{
    public class Complaint
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }

        public Student? Student { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = null!;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = null!; // Open, In progress, Resolved
    }
}
