using Microsoft.EntityFrameworkCore;
using ParkingSlotAllocatorAPI.Data;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Models;


namespace ParkingSlotAllocatorAPI.Services
{
    // Service class contains all business logic related to Users
    public class UserService
    {
        // DbContext object used to communicate with SQL Server
        private readonly ApplicationDbContext _context;

        // Constructor Injection
        // ASP.NET Core Dependency Injection automatically provides
        // ApplicationDbContext object.
        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================
        // Get All Users
        // ============================================

        public async Task<List<UserResponseDto>> GetUsers()
        {
            return await _context.Users
                .Select(u => new UserResponseDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email
                })
                .ToListAsync();
        }

        // ============================================
        // Get User By Id
        // ============================================

        public async Task<UserResponseDto?> GetUserById(int id)
        {
            return await _context.Users
                .Where(u => u.Id == id)
                .Select(u => new UserResponseDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email
                })
                .FirstOrDefaultAsync();
        }

        // ============================================
        // Update User
        // ============================================

        public async Task<ApiResponse<MessageResponseDto>> UpdateUser(
            int id,
            UpdateUserRequest request)
        {
            User? user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                throw new Exception("User not found.");
            }

            user.Username = request.Username;
            user.Email = request.Email;

            await _context.SaveChangesAsync();

            return new ApiResponse<MessageResponseDto>
            {
                Success = true,
                Message = "User updated successfully."
            };
        }

        // ============================================
        // Delete User
        // ============================================

        public async Task<ApiResponse<MessageResponseDto>> DeleteUser(int id)
        {
            User? user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                throw new Exception("User not found.");
            }

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            return new ApiResponse<MessageResponseDto>
            {
                Success = true,
                Message = "User deleted successfully."
            };
        }
    }
}