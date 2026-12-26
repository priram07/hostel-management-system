using System.ComponentModel.DataAnnotations;

namespace HostelAPI.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }

        public Student? Student { get; set; }

        [Required]
        [StringLength(7)]
        public string Month { get; set; } = null!; // yyyy-MM

        [Range(1.0, 100000.0)]
        public double Amount { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = null!; // Pending, Paid

        public DateTime? PaidDate { get; set; }
    }
}
