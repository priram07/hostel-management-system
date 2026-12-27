using System.ComponentModel.DataAnnotations;

namespace HostelWeb.DTOs
{
    public class UserCreateDTO
    {
        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Username must be 4 to 50 characters")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Password must be 6 to 50 characters")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required")]
        [AllowedValues("Admin", "Warden", "Student", ErrorMessage = "Role must be Admin, Warden or Student")]
        public string Role { get; set; } = string.Empty;

        // Required only when Role is Student
        [Display(Name = "Student")]
        public int? StudentId { get; set; }
    }

    public class UserUpdateDTO
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Role is required")]
        [AllowedValues("Admin", "Warden", "Student", ErrorMessage = "Role must be Admin, Warden or Student")]
        public string Role { get; set; } = string.Empty;

        [Display(Name = "Student")]

        public int? StudentId { get; set; }

        // Leave empty to keep the current password
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Password must be 6 to 50 characters")]
        [Display(Name = "New Password")]
        public string? NewPassword { get; set; }
    }

    public class UserReadDTO
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        [Display(Name = "Student")]
        public int? StudentId { get; set; }
    }

    public class LoginDTO
    {
        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }
}
