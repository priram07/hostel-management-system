using System.ComponentModel.DataAnnotations;

namespace HostelAPI.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [RegularExpression("^01[0-9]{9}$")]
        [StringLength(11)]
        public string Phone { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string Department { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string GuardianName { get; set; } = null!;

        [Required]
        [RegularExpression("^01[0-9]{9}$")]
        [StringLength(11)]
        public string GuardianPhone { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string Address { get; set; } = null!;

        public DateTime JoiningDate { get; set; }
    }
}
