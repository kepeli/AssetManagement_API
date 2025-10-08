using System.ComponentModel.DataAnnotations;

namespace Asset_Management_Application.Models.DTOs.AuthorizationDto
{
    public class RegisterDto
    {
        [Required]
        public String FirstName { get; set; }

        [Required]
        public String LastName { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        public String Email { get; set; }

        [Required]
        public String PhoneNumber { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public String Password { get; set; }

        [Required]
        public string[] Roles { get; set; }
    }
}
