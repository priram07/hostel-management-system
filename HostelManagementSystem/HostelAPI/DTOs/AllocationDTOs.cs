using System.ComponentModel.DataAnnotations;

namespace HostelAPI.DTOs
{
    public class AllocationCreateDTO : IValidatableObject
    {
        [Range(1, int.MaxValue, ErrorMessage = "Select a student")]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Select a room")]
        public int RoomId { get; set; }

        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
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
        public int RoomId { get; set; }

        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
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

        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public int RoomId { get; set; }

        public string RoomNo { get; set; } = string.Empty;

        public DateTime FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public bool IsActive { get; set; }
    }
}
