using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Services;

namespace ParkingSlotAllocatorAPI.Controllers
{
    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        // ==========================================================
        // Dependency Injection
        // ==========================================================

        private readonly RoleService _roleService;

        // ==========================================================
        // Constructor Injection
        // ASP.NET Core automatically injects RoleService
        // ==========================================================

        public RoleController(RoleService roleService)
        {
            _roleService = roleService;
        }

        // ==========================================================
        // Create Role
        // ==========================================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateRole(
            CreateRoleRequest request)
        {
            var response =
                await _roleService.CreateRole(request);

            return Ok(response);
        }

        // ==========================================================
        // Get All Roles
        // ==========================================================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            var response =
                await _roleService.GetRoles();

            return Ok(response);
        }

        // ==========================================================
        // Get Role By Id
        // ==========================================================

        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoleById(int id)
        {
            var response =
                await _roleService.GetRoleById(id);

            return Ok(response);
        }

        // ==========================================================
        // Update Role
        // ==========================================================

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRole(
            int id,
            UpdateRoleRequest request)
        {
            var response =
                await _roleService.UpdateRole(id, request);

            return Ok(response);
        }

        // ==========================================================
        // Delete Role
        // ==========================================================

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var response =
                await _roleService.DeleteRole(id);

            return Ok(response);
        }

        // ==========================================================
        // Assign Role
        // ==========================================================

        [Authorize(Roles = "Admin")]
        [HttpPost("assign")]
        public async Task<IActionResult> AssignRole(
            AssignRoleRequest request)
        {
            var response =
                await _roleService.AssignRole(request);

            return Ok(response);
        }

        // ==========================================================
        // Get Roles By User
        // ==========================================================

        [Authorize(Roles = "Admin")]
        [HttpGet("User/{userId}")]
        public async Task<IActionResult> GetRolesByUser(
            int userId)
        {
            var response =
                await _roleService.GetRolesByUser(userId);

            return Ok(response);
        }

        // ==========================================================
        // Get Users By Role
        // ==========================================================

        [Authorize(Roles = "Admin")]
        [HttpGet("Role/{roleId}")]
        public async Task<IActionResult> GetUsersByRole(
            int roleId)
        {
            var response =
                await _roleService.GetUsersByRole(roleId);

            return Ok(response);
        }
    }
}