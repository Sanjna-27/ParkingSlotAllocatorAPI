using Microsoft.EntityFrameworkCore;
using ParkingSlotAllocatorAPI.Models;

namespace ParkingSlotAllocatorAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        // Tables

        public DbSet<Vehicle> Vehicles { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<UserRole> UserRoles { get; set; }

        public DbSet<Permission> Permissions { get; set; }

        public DbSet<RolePermission> RolePermissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new
                {
                    ur.UserId,
                    ur.RoleId
                });

            modelBuilder.Entity<RolePermission>().HasKey(rp => new
            {
                rp.RoleId,
                rp.PermissionId
            });
        }
    }
}