using System.ComponentModel.DataAnnotations;
using HostelWeb.Validation;

namespace HostelWeb.DTOs
{
    public class StudentCreateDTO
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be 3 to 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression("^01[0-9]{9}$", ErrorMessage = "Phone must be 11 digits like 01712345678")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        [StringLength(50)]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Guardian name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Guardian name must be 3 to 100 characters")]
        [Display(Name = "Guardian Name")]
        public string GuardianName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Guardian phone is required")]
        [RegularExpression("^01[0-9]{9}$", ErrorMessage = "Guardian phone must be 11 digits like 01712345678")]
        [Display(Name = "Guardian Phone")]
        public string GuardianPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Address must be 5 to 200 characters")]
        public string Address { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [JoiningDate(ErrorMessage = "Joining date cannot be in the future")]
        [Display(Name = "Joining Date")]
        public DateTime JoiningDate { get; set; }
    }

    public class StudentUpdateDTO : StudentCreateDTO
    {
        [Required]
        public int Id { get; set; }
    }

    public class StudentReadDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        [Display(Name = "Guardian Name")]
        public string GuardianName { get; set; } = string.Empty;

        [Display(Name = "Guardian Phone")]
        public string GuardianPhone { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        [Display(Name = "Joining Date")]
        public DateTime JoiningDate { get; set; }
    }
}
