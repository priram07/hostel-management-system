using System.ComponentModel.DataAnnotations;

namespace HostelWeb.DTOs
{
    public class RoomCreateDTO
    {
        [Required(ErrorMessage = "Room number is required")]
        [StringLength(10, ErrorMessage = "Room number cannot be longer than 10 characters")]
        [Display(Name = "Room No")]
        public string RoomNo { get; set; } = string.Empty;

        [Range(0, 50, ErrorMessage = "Floor must be between 0 and 50")]
        public int Floor { get; set; }

        [Required(ErrorMessage = "Room type is required")]
        [AllowedValues("Single", "Double", "Triple", ErrorMessage = "Type must be Single, Double or Triple")]
        public string Type { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "Capacity must be between 1 and 10")]
        public int Capacity { get; set; }

        [Range(1.0, 100000.0, ErrorMessage = "Monthly rent must be between 1 and 100000")]
        [Display(Name = "Monthly Rent")]
        public double MonthlyRent { get; set; }
    }

    public class RoomUpdateDTO : RoomCreateDTO
    {
        [Required]
        public int Id { get; set; }
    }

    public class RoomReadDTO
    {
        public int Id { get; set; }

        [Display(Name = "Room No")]
        public string RoomNo { get; set; } = string.Empty;

        public int Floor { get; set; }

        public string Type { get; set; } = string.Empty;

        public int Capacity { get; set; }

        [Display(Name = "Monthly Rent")]
        public double MonthlyRent { get; set; }
    }
}
