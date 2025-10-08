using Asset_Management_Application.Models.DTOs.AssetDto;
using Asset_Management_Application.Models.DTOs.AuthorizationDto;
using Microsoft.AspNetCore.Identity;

namespace Asset_Management_Application.Interfaces
{
    public interface IAuthService
    {
        string CreateJWTToken(IdentityUser user, List<string> roles);
        Task<Response<string>> Register(RegisterDto registerDto);
        Task<LoginResponseDto> Login(LoginDto loginDto);
    }
}
