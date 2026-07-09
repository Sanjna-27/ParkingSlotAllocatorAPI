using Microsoft.EntityFrameworkCore;
using ParkingSlotAllocatorAPI.Data;
using ParkingSlotAllocatorAPI.Models;
using ParkingSlotAllocatorAPI.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace ParkingSlotAllocatorAPI.Services
{
    public class AuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;


        //Constructor
        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }


        // ==========================================================
        // Register User
        // Creates a new User account
        // Generates a random password
        // ==========================================================

        public async Task<ApiResponse<MessageResponseDto>> RegisterUser(RegisterRequest request)
        {
            // Check whether Email already exists

            bool emailExists = await _context.Users
                .AnyAsync(u => u.Email == request.Email);

            if (emailExists)
            {
                return new ApiResponse<MessageResponseDto>
                {
                    Success = false,
                    Message = "Email already exists"
                };
            }

            // Generate Random Password

            string generatedPassword =
                Guid.NewGuid()
                    .ToString("N")
                    .Substring(0, 8);

            // Create User Object

            User user = new User
            {
                Username = request.Username,
                Email = request.Email,
                Password = generatedPassword
            };

            // Add User to Database

            _context.Users.Add(user);

            // Save Changes

            await _context.SaveChangesAsync();

            // Return Success Response

            return new ApiResponse<MessageResponseDto>
            {
                Success = true,
                Message = $"User Registered Successfully. Password: {generatedPassword}"
            };
        }



        // ==========================================================
        // Login User
        // Validates Username and Password
        // Generates JWT Token after successful login
        // ==========================================================

        public async Task<ApiResponse<LoginResponseDto>> LoginUser(LoginRequest request)
        {
            // Search User by Username

            User? user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            // Check whether Username exists

            if (user == null)
            {
                return new ApiResponse<LoginResponseDto>
                {
                    Success = false,
                    Message = "Invalid Username"
                };
            }

            // Validate Password

            if (user.Password != request.Password)
            {
                return new ApiResponse<LoginResponseDto>
                {
                    Success = false,
                    Message = "Invalid Password"
                };
            }

            // Generate JWT Token with User Roles

            string token = await GenerateJwtToken(user);

            // Return Login Response

            return new ApiResponse<LoginResponseDto>
            {
                Success = true,
                Message = "Login Successful",

                Data = new LoginResponseDto
                {
                    Token = token
                }
            };
        }

        // ==========================================================
        // Generate JWT Token
        // Creates JWT containing UserId, Username and User Roles
        // ==========================================================

        private async Task<string> GenerateJwtToken(User user)
        {
            // Fetch all Roles assigned to the User

            List<string> roles = await _context.UserRoles
                .Where(ur => ur.UserId == user.Id)
                .Select(ur => ur.Role.RoleName)
                .ToListAsync();

            // Create Claims List

            List<Claim> claims = new List<Claim>
    {
        // Store User Id inside JWT
        new Claim("UserId", user.Id.ToString()),

        // Store Username inside JWT
        new Claim("Username", user.Username)
    };

            // Add all Roles to JWT

            foreach (string role in roles)
            {
                claims.Add(
                    new Claim(ClaimTypes.Role, role));
            }

            // Read Secret Key from appsettings.json

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            // Create Signing Credentials

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            // Generate JWT Token

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(1),   // Change later if required
                signingCredentials: credentials);

            // Convert Token into String

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }


        // ==========================================================
        // Reset Password
        // Validates Old Password and Updates New Password
        // ==========================================================

        public async Task<ApiResponse<MessageResponseDto>> ResetPassword(
            ResetPasswordRequest request)
        {
            // Search User by Username

            User? user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null)
            {
                return new ApiResponse<MessageResponseDto>
                {
                    Success = false,
                    Message = "Invalid Username"
                };
            }

            // Validate Old Password

            if (user.Password != request.OldPassword)
            {
                return new ApiResponse<MessageResponseDto>
                {
                    Success = false,
                    Message = "Old Password is incorrect"
                };
            }

            // Update Password

            user.Password = request.NewPassword;

            // Save Changes

            await _context.SaveChangesAsync();

            // Return Success Response

            return new ApiResponse<MessageResponseDto>
            {
                Success = true,
                Message = "Password Reset Successfully"
            };
        }



        // ==========================================================
        // Forgot Password
        // Generates a New Random Password
        // ==========================================================

        public async Task<ApiResponse<MessageResponseDto>> ForgotPassword(
            ForgotPasswordRequest request)
        {
            // Search User by Email

            User? user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
            {
                return new ApiResponse<MessageResponseDto>
                {
                    Success = false,
                    Message = "Email not found"
                };
            }

            // Generate New Random Password

            string newPassword =
                Guid.NewGuid()
                    .ToString("N")
                    .Substring(0, 8);

            // Update Password

            user.Password = newPassword;

            // Save Changes

            await _context.SaveChangesAsync();

            // Return Success Response

            return new ApiResponse<MessageResponseDto>
            {
                Success = true,
                Message = "Password Reset Successfully",

                Data = new MessageResponseDto
                {
                    Message = $"New Password : {newPassword}"
                }
            };
        }

        // ==========================================================
        // Logout User
        // Since JWT is Stateless, Logout is handled by the Client.
        // Client should delete the stored JWT Token.
        // ==========================================================

        public ApiResponse<LogoutResponseDto> LogoutUser()
        {
            return new ApiResponse<LogoutResponseDto>
            {
                Success = true,
                Message = "Logout Successful",

                Data = new LogoutResponseDto
                {
                    Message = "JWT Token removed successfully."
                }
            };
        }
    }
}
