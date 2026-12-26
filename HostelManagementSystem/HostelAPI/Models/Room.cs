using System.ComponentModel.DataAnnotations;

namespace HostelAPI.Models
{
    public class Room
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string RoomNo { get; set; } = null!;

        [Range(0, 50)]
        public int Floor { get; set; }

        [Required]
        [StringLength(20)]
        public string Type { get; set; } = null!; // Single, Double, Triple

        [Range(1, 10)]
        public int Capacity { get; set; }

        [Range(1.0, 100000.0)]
        public double MonthlyRent { get; set; }
    }
}
