using Asset_Management_Application.Data;
using Asset_Management_Application.Interfaces;
using Asset_Management_Application.Models.Domains;
using Asset_Management_Application.Models.DTOs.AssetDto;
using Asset_Management_Application.Models.DTOs.AuthorizationDto;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace Asset_Management_Application.Services.Authorization
{
    public class AuthService : IAuthService
    {
        private IConfiguration configuration;
        private UserManager<IdentityUser> userManager;
        private RoleManager<IdentityRole> roleManager;
        private AssetManagementDbContext dbContext;

        public AuthService(IConfiguration configuration, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, AssetManagementDbContext dbContext)
        {
            this.configuration = configuration;
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.dbContext = dbContext;
        }

        public string CreateJWTToken(IdentityUser user, List<string> roles)
        {
            // Create claims
            var claims = new List<Claim>();

            claims.Add(new Claim(ClaimTypes.Email, user.Email));

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                configuration["Jwt:Issuer"],
                configuration["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddMinutes(360),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<Response<string>> Register(RegisterDto registerDto)
        {
            // 1. Check if email already exists
            var existingUser = await userManager.FindByEmailAsync(registerDto.Email);
            if (existingUser != null)
            {
                return new Response<string>
                {
                    Message = "Email already exists",
                    Success = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    Data = null
                };
            }

            // 2. Check if email exists in custom User table
            var existingCustomUser = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == registerDto.Email);
            if (existingCustomUser != null)
            {
                return new Response<string>
                {
                    Message = "Email already exists in system",
                    Success = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    Data = null
                };
            }

            // 3. Validate roles exist
            if (registerDto.Roles != null && registerDto.Roles.Any())
            {
                var invalidRoles = new List<string>();

                foreach (var role in registerDto.Roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        invalidRoles.Add(role);
                    }
                }

                if (invalidRoles.Any())
                {
                    return new Response<string>
                    {
                        Message = $"Invalid roles: {string.Join(", ", invalidRoles)}",
                        Success = false,
                        StatusCode = HttpStatusCode.BadRequest,
                        Data = null
                    };
                }
            }

            // 4. Create user (only if validation passes)
            var identityUser = new IdentityUser
            {
                UserName = $"{registerDto.FirstName}{registerDto.LastName }", // Usually set username to email too
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber
            };

            var identityResult = await userManager.CreateAsync(identityUser, registerDto.Password);

            if (!identityResult.Succeeded)
            {
                return new Response<string>
                {
                    Message = "User creation failed: " + string.Join(", ", identityResult.Errors.Select(e => e.Description)),
                    Success = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    Data = null
                };
            }

            // DYNAMICALLY GET ASPNETROLES ID BASED ON ROLE NAME
            string roleId = null;

            if (registerDto.Roles != null && registerDto.Roles.Any())
            {

                // Since Roles is an array, take the first role for RoleId
                var firstRoleName = registerDto.Roles[0];

                // Find the Identity role by name to get its ID
                var identityRole = await roleManager.FindByNameAsync(firstRoleName);
                if (identityRole != null)
                {
                    roleId = identityRole.Id; // This is the AspNetRoles.Id (e.g., "153cb7d9-edbd-4d01-bac1-3d4864ef0e4f")

                    // Add user to the Identity role
                    var addToRoleResult = await userManager.AddToRoleAsync(identityUser, firstRoleName);
                    if (!addToRoleResult.Succeeded)
                    {
                        // Handle role assignment error if needed
                        return new Response<string>
                        {
                            Message = $"Role '{registerDto.Roles}' does not exist in the system",
                            Success = false,
                            StatusCode = HttpStatusCode.BadRequest,
                            Data = null
                        };
                    }
                }
                else
                {
                    // Role doesn't exist - you might want to create it or return an error
                    return new Response<string>
                    {
                        Message = $"Role '{registerDto.Roles}' does not exist in the system",
                        Success = false,
                        StatusCode = HttpStatusCode.BadRequest,
                        Data = null
                    };
                }
            }



            // 6. Create Custom User in your User table
            try
            {
                var customUser = new User
                {
                    Id = Guid.NewGuid(),
                    //IdentityUserId = identityUser.Id, // Link to Identity User
                    Email = registerDto.Email,
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    Department = "",
                    RoleId = roleId
                };

                await dbContext.Users.AddAsync(customUser);
                await dbContext.SaveChangesAsync();

                // 7. Add ASP.NET Identity Roles
                //if (registerDto.Roles != null && registerDto.Roles.Any())
                //{
                //    identityResult = await userManager.AddToRolesAsync(identityUser, registerDto.Roles);

                //    if (!identityResult.Succeeded)
                //    {
                //        // Optional: Delete the custom user if role assignment fails
                //        dbContext.Users.Remove(customUser);
                //        await dbContext.SaveChangesAsync();

                //        // Delete the identity user as well
                //        await userManager.DeleteAsync(identityUser);

                //        return new Response<string>
                //        {
                //            Message = "User created but role assignment failed: " +
                //                     string.Join(", ", identityResult.Errors.Select(e => e.Description)),
                //            Success = false,
                //            StatusCode = HttpStatusCode.BadRequest,
                //            Data = null
                //        };
                //    }
                //}

                return new Response<string>
                {
                    Message = "User was registered successfully! Please login.",
                    Success = true,
                    StatusCode = HttpStatusCode.Created,
                    Data = null
                };
            }
            catch (Exception ex)
            {
                // Rollback: Delete the identity user if custom user creation fails
                await userManager.DeleteAsync(identityUser);

                return new Response<string>
                {
                    Message = $"User registration failed: {ex.Message}",
                    Success = false,
                    StatusCode = HttpStatusCode.InternalServerError,
                    Data = null
                };
            }













            //if (identityResult.Succeeded)
            //{
            //    // 5. Add roles to User
            //    if (registerDto.Roles != null && registerDto.Roles.Any())
            //    {
            //        identityResult = await userManager.AddToRolesAsync(identityUser, registerDto.Roles);

            //        if (identityResult.Succeeded)
            //        {
            //            return new Response<string>
            //            {
            //                Message = "User was registered! Please Login",
            //                Success = true,
            //                StatusCode = HttpStatusCode.Created,
            //                Data = null
            //            };
            //        }
            //        else
            //        {
            //            // Role assignment failed - provide specific error
            //            return new Response<string>
            //            {
            //                Message = "User created but role assignment failed: " +
            //                         string.Join(", ", identityResult.Errors.Select(e => e.Description)),
            //                Success = false,
            //                StatusCode = HttpStatusCode.BadRequest,
            //                Data = null
            //            };
            //        }
            //    }

            //    // User created successfully without roles
            //    return new Response<string>
            //    {
            //        Message = "User registered successfully (no roles assigned)",
            //        Success = true,
            //        StatusCode = HttpStatusCode.Created,
            //        Data = null
            //    };
            //}

            //// 5. User creation failed
            //return new Response<string>
            //{
            //    Message = "User creation failed: " + string.Join(", ", identityResult.Errors.Select(e => e.Description)),
            //    Success = false,
            //    StatusCode = HttpStatusCode.BadRequest,
            //    Data = null
            //};
        }


        public async Task<LoginResponseDto> Login(LoginDto loginDto)
        {
            var user = await userManager.FindByEmailAsync(loginDto.Email);
            if (user != null)
            {
                var checkPasswordResult = await userManager.CheckPasswordAsync(user, loginDto.Password);

                if (checkPasswordResult)
                {
                    // Get Rols for this user
                    var roles = await userManager.GetRolesAsync(user);

                    if (roles != null)
                    {
                        //Create Token

                        var jwtToken = CreateJWTToken(user, roles.ToList());

                        return new LoginResponseDto
                        {
                            Message = "Login Succcessful",
                            Success = true,
                            Token = jwtToken,
                            StatusCode = HttpStatusCode.OK,
                            Data = new UserDataDto
                            {
                                UserName = user.UserName,
                                Email = user.Email,
                                PhoneNumber = user.PhoneNumber
                            }
                        };
                    }                  
                }
            }
            return new LoginResponseDto
            {
                Message = "Username or Password Incorrect",
                Success = false,
                StatusCode = HttpStatusCode.BadRequest,
                Data = null
            };
        }

    }
}
