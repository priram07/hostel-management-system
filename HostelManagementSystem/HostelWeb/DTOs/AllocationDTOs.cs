using System.ComponentModel.DataAnnotations;

namespace HostelWeb.DTOs
{
    public class AllocationCreateDTO : IValidatableObject
    {
        [Range(1, int.MaxValue, ErrorMessage = "Select a student")]
        [Display(Name = "Student")]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Select a room")]
        [Display(Name = "Room")]
        public int RoomId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "From Date")]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "To Date")]
        public DateTime? ToDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FromDate == DateTime.MinValue)
                yield return new ValidationResult("From date is required", new[] { nameof(FromDate) });

            if (ToDate.HasValue && ToDate.Value.Date <= FromDate.Date)
                yield return new ValidationResult("To date must be after the from date", new[] { nameof(ToDate) });
        }
    }

    public class AllocationUpdateDTO : IValidatableObject
    {
        [Required]
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Select a room")]
        [Display(Name = "Room")]
        public int RoomId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "From Date")]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "To Date")]
        public DateTime? ToDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FromDate == DateTime.MinValue)
                yield return new ValidationResult("From date is required", new[] { nameof(FromDate) });

            if (ToDate.HasValue && ToDate.Value.Date <= FromDate.Date)
                yield return new ValidationResult("To date must be after the from date", new[] { nameof(ToDate) });
        }
    }

    public class AllocationReadDTO
    {
        public int Id { get; set; }

        [Display(Name = "Student")]
        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        [Display(Name = "Room")]
        public int RoomId { get; set; }

        [Display(Name = "Room No")]
        public string RoomNo { get; set; } = string.Empty;

        [Display(Name = "From Date")]
        public DateTime FromDate { get; set; }

        [Display(Name = "To Date")]
        public DateTime? ToDate { get; set; }

        public bool IsActive { get; set; }
    }
}
