using System.ComponentModel.DataAnnotations;

namespace AppointmentAPI.DTOs
{
    public class RegisterDTO
    {
        [Required,EmailAddress]
        public string? Email { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Password { get; set; }
    }
}
