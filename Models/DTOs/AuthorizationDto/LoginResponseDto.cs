using System.Net;

namespace Asset_Management_Application.Models.DTOs.AuthorizationDto
{
    public class LoginResponseDto
    {
        public LoginResponseDto()
        {
            Data = new UserDataDto(); // Initialize here
        }
        public string Message { get; set; }
        public bool Success { get; set; } = false;
        public string Token { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public UserDataDto Data { get; set; }

    }

    public class UserDataDto
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}
