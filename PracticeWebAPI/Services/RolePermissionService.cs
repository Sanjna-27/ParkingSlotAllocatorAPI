using Microsoft.EntityFrameworkCore;
using ParkingSlotAllocatorAPI.Data;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Models;

namespace ParkingSlotAllocatorAPI.Services
{
    // ==========================================================
    // Service responsible for Role-Permission Mapping
    // ==========================================================

    public class RolePermissionService
    {
        // Database Context
        private readonly ApplicationDbContext _context;

        // Constructor Injection
        public RolePermissionService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================================
        // Assign Permission To Role
        // ==========================================================

        public async Task<ApiResponse<MessageResponseDto>> AssignPermission(
            AssignPermissionRequest request)
        {
            bool roleExists = await _context.Roles
                .AnyAsync(r => r.Id == request.RoleId);

            if (!roleExists)
            {
                throw new Exception("Role not found.");
            }

            bool permissionExists = await _context.Permissions
                .AnyAsync(p => p.Id == request.PermissionId);

            if (!permissionExists)
            {
                throw new Exception("Permission not found.");
            }

            bool alreadyAssigned = await _context.RolePermissions
                .AnyAsync(rp =>
                    rp.RoleId == request.RoleId &&
                    rp.PermissionId == request.PermissionId);

            if (alreadyAssigned)
            {
                throw new Exception("Permission already assigned to this role.");
            }

            RolePermission rolePermission = new RolePermission
            {
                RoleId = request.RoleId,
                PermissionId = request.PermissionId
            };

            _context.RolePermissions.Add(rolePermission);

            await _context.SaveChangesAsync();

            return new ApiResponse<MessageResponseDto>
            {
                Success = true,
                Message = "Permission assigned successfully.",
                Data = new MessageResponseDto
                {
                    Message = "Permission assigned successfully."
                }
            };
        }

        // ==========================================================
        // Get Permissions By Role
        // ==========================================================

        public async Task<List<PermissionInRoleResponseDto>>
            GetPermissionsByRole(int roleId)
        {
            return await _context.RolePermissions
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => new PermissionInRoleResponseDto
                {
                    PermissionId = rp.Permission.Id,
                    PermissionName = rp.Permission.PermissionName,
                    Description = rp.Permission.Description
                })
                .ToListAsync();
        }

        // ==========================================================
        // Remove Permission From Role
        // ==========================================================

        public async Task<ApiResponse<MessageResponseDto>> RemovePermission(
            RemovePermissionRequest request)
        {
            RolePermission? rolePermission =
                await _context.RolePermissions
                .FirstOrDefaultAsync(rp =>
                    rp.RoleId == request.RoleId &&
                    rp.PermissionId == request.PermissionId);

            if (rolePermission == null)
            {
                throw new Exception("Role Permission mapping not found.");
            }

            _context.RolePermissions.Remove(rolePermission);

            await _context.SaveChangesAsync();

            return new ApiResponse<MessageResponseDto>
            {
                Success = true,
                Message = "Permission removed successfully.",
                Data = new MessageResponseDto
                {
                    Message = "Permission removed successfully."
                }
            };
        }

        // ==========================================================
        // Get Roles By Permission
        // ==========================================================

        public async Task<List<RoleWithPermissionResponseDto>>
            GetRolesByPermission(int permissionId)
        {
            return await _context.RolePermissions
                .Where(rp => rp.PermissionId == permissionId)
                .Select(rp => new RoleWithPermissionResponseDto
                {
                    RoleId = rp.Role.Id,
                    RoleName = rp.Role.RoleName,
                    Description = rp.Role.Description
                })
                .ToListAsync();
        }
    }
}