using Microsoft.EntityFrameworkCore;
using ParkingSlotAllocatorAPI.Data;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Models;

namespace ParkingSlotAllocatorAPI.Services
{
    // ==========================================================
    // Permission Service
    // Contains all business logic related to Permissions
    // ==========================================================

    public class PermissionService
    {
        // DbContext object used to communicate with SQL Server
        private readonly ApplicationDbContext _context;

        // Constructor Injection
        // ASP.NET Core Dependency Injection automatically
        // injects ApplicationDbContext object.
        public PermissionService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================================
        // Create Permission
        // ==========================================================

        public async Task<ApiResponse<PermissionResponseDto>> CreatePermission(
            CreatePermissionRequest request)
        {
            bool permissionExists = await _context.Permissions
                .AnyAsync(p => p.PermissionName == request.PermissionName);

            if (permissionExists)
            {
                throw new Exception("Permission already exists.");
            }

            Permission permission = new Permission
            {
                PermissionName = request.PermissionName,
                Description = request.Description
            };

            _context.Permissions.Add(permission);

            await _context.SaveChangesAsync();

            PermissionResponseDto dto = new PermissionResponseDto
            {
                Id = permission.Id,
                PermissionName = permission.PermissionName,
                Description = permission.Description
            };

            return new ApiResponse<PermissionResponseDto>
            {
                Success = true,
                Message = "Permission created successfully.",
                Data = dto
            };
        }

        // ==========================================================
        // Get All Permissions
        // ==========================================================

        public async Task<ApiResponse<List<PermissionResponseDto>>> GetPermissions()
        {
            List<PermissionResponseDto> permissions =
                await _context.Permissions
                .Select(p => new PermissionResponseDto
                {
                    Id = p.Id,
                    PermissionName = p.PermissionName,
                    Description = p.Description
                })
                .ToListAsync();

            return new ApiResponse<List<PermissionResponseDto>>
            {
                Success = true,
                Message = "Permissions fetched successfully.",
                Data = permissions
            };
        }

        /// ==========================================================
        // Get Permission By Id
        // ==========================================================

        public async Task<ApiResponse<PermissionResponseDto>> GetPermissionById(int id)
        {
            Permission? permission = await _context.Permissions
                .FirstOrDefaultAsync(p => p.Id == id);

            if (permission == null)
            {
                throw new Exception("Permission not found.");
            }

            PermissionResponseDto dto = new PermissionResponseDto
            {
                Id = permission.Id,
                PermissionName = permission.PermissionName,
                Description = permission.Description
            };

            return new ApiResponse<PermissionResponseDto>
            {
                Success = true,
                Message = "Permission fetched successfully.",
                Data = dto
            };
        }

        // ==========================================================
        // Update Permission
        // ==========================================================

        public async Task<ApiResponse<PermissionResponseDto>> UpdatePermission(
            int id,
            UpdatePermissionRequest request)
        {
            Permission? permission = await _context.Permissions
                .FirstOrDefaultAsync(p => p.Id == id);

            if (permission == null)
            {
                throw new Exception("Permission not found.");
            }

            permission.PermissionName = request.PermissionName;
            permission.Description = request.Description;

            await _context.SaveChangesAsync();

            PermissionResponseDto dto = new PermissionResponseDto
            {
                Id = permission.Id,
                PermissionName = permission.PermissionName,
                Description = permission.Description
            };

            return new ApiResponse<PermissionResponseDto>
            {
                Success = true,
                Message = "Permission updated successfully.",
                Data = dto
            };
        }

        // ==========================================================
        // Delete Permission
        // ==========================================================

        public async Task<ApiResponse<MessageResponseDto>> DeletePermission(int id)
        {
            Permission? permission = await _context.Permissions
                .FirstOrDefaultAsync(p => p.Id == id);

            if (permission == null)
            {
                throw new Exception("Permission not found.");
            }

            bool assignedToRole = await _context.RolePermissions
                .AnyAsync(rp => rp.PermissionId == id);

            if (assignedToRole)
            {
                throw new Exception(
                    "Permission cannot be deleted because it is assigned to one or more roles.");
            }

            _context.Permissions.Remove(permission);

            await _context.SaveChangesAsync();

            return new ApiResponse<MessageResponseDto>
            {
                Success = true,
                Message = "Permission deleted successfully.",
                Data = new MessageResponseDto
                {
                    Message = "Permission deleted successfully."
                }
            };
        }
    }
    }
