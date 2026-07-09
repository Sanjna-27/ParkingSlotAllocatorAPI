using Microsoft.AspNetCore.Mvc;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Services;
using Microsoft.AspNetCore.Authorization;

namespace ParkingSlotAllocatorAPI.Controllers
{
    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class PermissionController : ControllerBase
    {
        // Dependency Injection
        private readonly PermissionService _permissionService;

        // Constructor Injection
        public PermissionController(
            PermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        // ==========================================================
        // Create Permission
        // ==========================================================
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreatePermission(
            CreatePermissionRequest request)
        {
            var permission =
                await _permissionService.CreatePermission(request);

            return Ok(permission);
        }

        // ==========================================================
        // Get All Permissions
        // ==========================================================

        [HttpGet]
        public async Task<IActionResult> GetPermissions()
        {
            var permissions =
                await _permissionService.GetPermissions();

            return Ok(permissions);
        }

        // ==========================================================
        // Get Permission By Id
        // ==========================================================

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPermissionById(int id)
        {
            var permission =
                await _permissionService.GetPermissionById(id);

            if (permission == null)
            {
                return NotFound();
            }

            return Ok(permission);
        }

        // ==========================================================
        // Update Permission
        // ==========================================================
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePermission(
            int id,
            UpdatePermissionRequest request)
        {
            var response =
                await _permissionService.UpdatePermission(id, request);

            return Ok(response);
        }

        // ==========================================================
        // Delete Permission
        // ==========================================================
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePermission(int id)
        {
            var response =
                await _permissionService.DeletePermission(id);

            return Ok(response);
        }
    }
}