using Microsoft.EntityFrameworkCore;
using ParkingSlotAllocatorAPI.Data;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Models;

namespace ParkingSlotAllocatorAPI.Services
{
    public class RoleService
    {
        // ==========================================================
        // Dependency Injection
        // ApplicationDbContext object used to communicate with SQL Server
        // ==========================================================

        private readonly ApplicationDbContext _context;

        // ==========================================================
        // Constructor Injection
        // ASP.NET Core automatically injects ApplicationDbContext
        // ==========================================================

        public RoleService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================================
        // Create Role
        // Creates a new Role and returns Role DTO
        // ==========================================================

        public async Task<ApiResponse<RoleResponseDto>> CreateRole(
            CreateRoleRequest request)
        {
            bool roleExists = await _context.Roles
                .AnyAsync(r => r.RoleName == request.RoleName);

            if (roleExists)
            {
                throw new Exception("Role already exists.");
            }

            Role role = new Role
            {
                RoleName = request.RoleName,
                Description = request.Description
            };

            _context.Roles.Add(role);

            await _context.SaveChangesAsync();

            RoleResponseDto dto = new RoleResponseDto
            {
                Id = role.Id,
                RoleName = role.RoleName,
                Description = role.Description
            };

            return new ApiResponse<RoleResponseDto>
            {
                Success = true,
                Message = "Role created successfully.",
                Data = dto
            };
        }

        // ==========================================================
        // Get All Roles
        // ==========================================================

        public async Task<ApiResponse<List<RoleResponseDto>>> GetRoles()
        {
            List<RoleResponseDto> roles = await _context.Roles
                .Select(r => new RoleResponseDto
                {
                    Id = r.Id,
                    RoleName = r.RoleName,
                    Description = r.Description
                })
                .ToListAsync();

            return new ApiResponse<List<RoleResponseDto>>
            {
                Success = true,
                Message = "Roles fetched successfully.",
                Data = roles
            };
        }

        // ==========================================================
        // Get Role By Id
        // ==========================================================

        public async Task<ApiResponse<RoleResponseDto>> GetRoleById(int id)
        {
            Role? role = await _context.Roles
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
            {
                throw new Exception("Role not found.");
            }

            RoleResponseDto dto = new RoleResponseDto
            {
                Id = role.Id,
                RoleName = role.RoleName,
                Description = role.Description
            };

            return new ApiResponse<RoleResponseDto>
            {
                Success = true,
                Message = "Role fetched successfully.",
                Data = dto
            };
        }

        // ==========================================================
        // Update Role
        // ==========================================================

        public async Task<ApiResponse<RoleResponseDto>> UpdateRole(
            int id,
            UpdateRoleRequest request)
        {
            Role? role = await _context.Roles
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
            {
                throw new Exception("Role not found.");
            }

            bool roleExists = await _context.Roles.AnyAsync(r =>
                r.RoleName == request.RoleName &&
                r.Id != id);

            if (roleExists)
            {
                throw new Exception("Role already exists.");
            }

            role.RoleName = request.RoleName;
            role.Description = request.Description;

            await _context.SaveChangesAsync();

            RoleResponseDto dto = new RoleResponseDto
            {
                Id = role.Id,
                RoleName = role.RoleName,
                Description = role.Description
            };

            return new ApiResponse<RoleResponseDto>
            {
                Success = true,
                Message = "Role updated successfully.",
                Data = dto
            };
        }

        // ==========================================================
        // Delete Role
        // Deletes Role only if it is not assigned to any User
        // or Permission
        // ==========================================================

        public async Task<ApiResponse<MessageResponseDto>> DeleteRole(int id)
        {
            // Find Role

            Role? role = await _context.Roles
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
            {
                throw new Exception("Role not found.");
            }

            // Check User Assignment

            bool assignedToUsers = await _context.UserRoles
                .AnyAsync(ur => ur.RoleId == id);

            if (assignedToUsers)
            {
                throw new Exception(
                    "Role cannot be deleted because it is assigned to one or more users.");
            }

            // Check Permission Assignment

            bool assignedToPermissions = await _context.RolePermissions
                .AnyAsync(rp => rp.RoleId == id);

            if (assignedToPermissions)
            {
                throw new Exception(
                    "Role cannot be deleted because it is assigned to one or more permissions.");
            }

            // Delete Role

            _context.Roles.Remove(role);

            await _context.SaveChangesAsync();

            return new ApiResponse<MessageResponseDto>
            {
                Success = true,
                Message = "Role deleted successfully.",
                Data = new MessageResponseDto
                {
                    Message = "Role deleted successfully."
                }
            };
        }

        // ==========================================================
        // Assign Role To User
        // ==========================================================

        public async Task<ApiResponse<MessageResponseDto>> AssignRole(
            AssignRoleRequest request)
        {
            User? user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId);

            if (user == null)
            {
                throw new Exception("User not found.");
            }

            Role? role = await _context.Roles
                .FirstOrDefaultAsync(r => r.Id == request.RoleId);

            if (role == null)
            {
                throw new Exception("Role not found.");
            }

            bool alreadyAssigned =
                await _context.UserRoles.AnyAsync(
                    ur => ur.UserId == request.UserId &&
                          ur.RoleId == request.RoleId);

            if (alreadyAssigned)
            {
                throw new Exception("Role already assigned.");
            }

            UserRole userRole = new UserRole
            {
                UserId = request.UserId,
                RoleId = request.RoleId
            };

            _context.UserRoles.Add(userRole);

            await _context.SaveChangesAsync();

            return new ApiResponse<MessageResponseDto>
            {
                Success = true,
                Message = "Role assigned successfully.",
                Data = new MessageResponseDto
                {
                    Message = "Role assigned successfully."
                }
            };
        }

        // ==========================================================
        // Get Roles By User
        // ==========================================================

        public async Task<ApiResponse<List<UserRoleResponseDto>>> GetRolesByUser(
            int userId)
        {
            bool userExists = await _context.Users
                .AnyAsync(u => u.Id == userId);

            if (!userExists)
            {
                throw new Exception("User not found.");
            }

            List<UserRoleResponseDto> roles =
                await _context.UserRoles
                    .Where(ur => ur.UserId == userId)
                    .Select(ur => new UserRoleResponseDto
                    {
                        RoleId = ur.Role.Id,
                        RoleName = ur.Role.RoleName
                    })
                    .ToListAsync();

            return new ApiResponse<List<UserRoleResponseDto>>
            {
                Success = true,
                Message = "Roles fetched successfully.",
                Data = roles
            };
        }

        // ==========================================================
        // Get Users By Role
        // ==========================================================

        public async Task<ApiResponse<List<UserInRoleResponseDto>>> GetUsersByRole(
            int roleId)
        {
            bool roleExists = await _context.Roles
                .AnyAsync(r => r.Id == roleId);

            if (!roleExists)
            {
                throw new Exception("Role not found.");
            }

            List<UserInRoleResponseDto> users =
                await _context.UserRoles
                    .Where(ur => ur.RoleId == roleId)
                    .Select(ur => new UserInRoleResponseDto
                    {
                        UserId = ur.User.Id,
                        Username = ur.User.Username,
                        Email = ur.User.Email
                    })
                    .ToListAsync();

            return new ApiResponse<List<UserInRoleResponseDto>>
            {
                Success = true,
                Message = "Users fetched successfully.",
                Data = users
            };
        }
    }
}
