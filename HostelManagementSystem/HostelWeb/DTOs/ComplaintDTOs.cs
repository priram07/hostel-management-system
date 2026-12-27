using System.ComponentModel.DataAnnotations;

namespace HostelWeb.DTOs
{
    // New complaints always start as "Open"
    public class ComplaintCreateDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "Select a student")]
        [Display(Name = "Student")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be 3 to 100 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Description must be 10 to 500 characters")]
        public string Description { get; set; } = string.Empty;
    }

    public class ComplaintUpdateDTO
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be 3 to 100 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Description must be 10 to 500 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status is required")]
        [AllowedValues("Open", "In progress", "Resolved", ErrorMessage = "Status must be Open, In progress or Resolved")]
        public string Status { get; set; } = string.Empty;
    }

    public class ComplaintReadDTO
    {
        public int Id { get; set; }
        [Display(Name = "Student")]
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
