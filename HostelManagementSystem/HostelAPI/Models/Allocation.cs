using System.ComponentModel.DataAnnotations;

namespace HostelAPI.Models
{
    public class Allocation
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }

        public Student? Student { get; set; }

        public int RoomId { get; set; }

        public Room? Room { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}
