using System.ComponentModel.DataAnnotations;

namespace Asset_Management_Application.Models.DTOs.AuthorizationDto
{
    public class LoginDto
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
