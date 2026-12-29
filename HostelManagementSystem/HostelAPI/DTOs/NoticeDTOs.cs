using System.ComponentModel.DataAnnotations;

namespace HostelAPI.DTOs
{
    public class NoticeCreateDTO
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be 3 to 100 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Message must be 5 to 1000 characters")]
        public string Message { get; set; } = string.Empty;
    }

    public class NoticeUpdateDTO : NoticeCreateDTO
    {
        [Required]
        public int Id { get; set; }
    }

    public class NoticeReadDTO
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime PostedDate { get; set; }
    }
}
