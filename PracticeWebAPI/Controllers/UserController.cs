using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Services;
using Microsoft.AspNetCore.Authorization;

namespace ParkingSlotAllocatorAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        // Dependency Injection
        private readonly UserService _userService;

        // Constructor Injection
        public UserController(UserService userService)
        {
            _userService = userService;
        }

        // ============================================
        // Get All Users
        // ============================================

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsers();

            return Ok(users);
        }

        // ============================================
        // Get User By Id
        // ============================================

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserById(id);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        // ============================================
        // Update User
        // ============================================

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(
            int id,
            UpdateUserRequest request)
        {
            var response =
                await _userService.UpdateUser(id, request);

            return Ok(response);
        }

        // ============================================
        // Delete User
        // ============================================

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var response =
                await _userService.DeleteUser(id);

            return Ok(response);
        }
    }
}