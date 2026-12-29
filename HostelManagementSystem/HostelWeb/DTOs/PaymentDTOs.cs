using System.ComponentModel.DataAnnotations;

namespace HostelWeb.DTOs
{
    public class PaymentCreateDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "Select a student")]
        [Display(Name = "Student")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Month is required")]
        [RegularExpression(@"^\d{4}-(0[1-9]|1[0-2])$", ErrorMessage = "Month must be yyyy-MM, like 2026-12")]
        public string Month { get; set; } = string.Empty;

        [Range(1.0, 100000.0, ErrorMessage = "Amount must be between 1 and 100000")]
        public double Amount { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [AllowedValues("Pending", "Paid", ErrorMessage = "Status must be Pending or Paid")]
        public string Status { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Paid Date")]
        public DateTime? PaidDate { get; set; }
    }

    public class PaymentUpdateDTO
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Month is required")]
        [RegularExpression(@"^\d{4}-(0[1-9]|1[0-2])$", ErrorMessage = "Month must be yyyy-MM, like 2026-12")]
        public string Month { get; set; } = string.Empty;

        [Range(1.0, 100000.0, ErrorMessage = "Amount must be between 1 and 100000")]
        public double Amount { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [AllowedValues("Pending", "Paid", ErrorMessage = "Status must be Pending or Paid")]
        public string Status { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Paid Date")]
        public DateTime? PaidDate { get; set; }
    }

    public class PaymentReadDTO
    {
        public int Id { get; set; }

        [Display(Name = "Student")]
        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string Month { get; set; } = string.Empty;

        public double Amount { get; set; }

        public string Status { get; set; } = string.Empty;

        [Display(Name = "Paid Date")]
        public DateTime? PaidDate { get; set; }
    }
}
