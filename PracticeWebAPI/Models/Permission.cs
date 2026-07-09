namespace ParkingSlotAllocatorAPI.Models
{
    // Represents a Permission that can be assigned to a Role
    public class Permission
    {
        public int Id { get; set; }

        public string PermissionName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // Navigation Property
        public ICollection<RolePermission> RolePermissions { get; set; }
            = new List<RolePermission>();
    }
}