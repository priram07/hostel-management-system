using System.ComponentModel.DataAnnotations;

namespace HostelAPI.Validation
{
    // Custom validation: joining date must be a real date and cannot be in the future
    public class JoiningDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not DateTime date || date == DateTime.MinValue)
                return new ValidationResult("Joining date is required");

            if (date.Date > DateTime.Today)
                return new ValidationResult(ErrorMessage ?? "Joining date cannot be in the future");

            return ValidationResult.Success;
        }
    }
}
