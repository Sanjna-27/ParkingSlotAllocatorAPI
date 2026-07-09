using Microsoft.AspNetCore.Mvc;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Services;
using Microsoft.AspNetCore.Authorization;

namespace ParkingSlotAllocatorAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("[controller]")]
    [ApiController]
    public class RolePermissionController : ControllerBase
    {
        // Dependency Injection
        private readonly RolePermissionService _rolePermissionService;

        // Constructor Injection
        public RolePermissionController(
            RolePermissionService rolePermissionService)
        {
            _rolePermissionService = rolePermissionService;
        }

        // ==========================================================
        // Assign Permission To Role
        // ==========================================================

        [HttpPost("AssignPermission")]
        public async Task<IActionResult> AssignPermission(
            AssignPermissionRequest request)
        {
            var response =
                await _rolePermissionService.AssignPermission(request);

            return Ok(response);
        }

        // ==========================================================
        // Get Permissions By Role
        // ==========================================================

        [HttpGet("Role/{roleId}")]
        public async Task<IActionResult> GetPermissionsByRole(int roleId)
        {
            var permissions =
                await _rolePermissionService.GetPermissionsByRole(roleId);

            return Ok(permissions);
        }

        // ==========================================================
        // Remove Permission From Role
        // ==========================================================

        [HttpDelete("RemovePermission")]
        public async Task<IActionResult> RemovePermission(
            RemovePermissionRequest request)
        {
            var response =
                await _rolePermissionService.RemovePermission(request);

            return Ok(response);
        }

        // ==========================================================
        // Get Roles By Permission
        // ==========================================================

        [HttpGet("Permission/{permissionId}")]
        public async Task<IActionResult> GetRolesByPermission(int permissionId)
        {
            var roles =
                await _rolePermissionService.GetRolesByPermission(permissionId);

            return Ok(roles);
        }
    }
}