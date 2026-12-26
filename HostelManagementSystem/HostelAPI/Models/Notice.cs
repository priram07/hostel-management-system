using System.ComponentModel.DataAnnotations;

namespace HostelAPI.Models
{
    public class Notice
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = null!;

        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = null!;

        public DateTime PostedDate { get; set; }
    }
}
