using Microsoft.EntityFrameworkCore;
using InventoryManagement.DataAccess.EntityConfigurations.Commons;
using InventoryManagement.Domain.Entities.Users;

namespace InventoryManagement.DataAccess.EntityConfigurations.Configurations;

public class RolePermissionConfiguration : IEntityConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RolePermission>()
            .HasOne(rolePermission => rolePermission.Role)
            .WithMany()
            .HasForeignKey(rolePermission => rolePermission.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rolePermission => rolePermission.Permission)
            .WithMany()
            .HasForeignKey(rolePermission => rolePermission.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RolePermission>().HasData(
            new RolePermission() { Id = 1, RoleId = 1, PermissionId = 1, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 2, RoleId = 1, PermissionId = 2, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 3, RoleId = 1, PermissionId = 3, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 4, RoleId = 1, PermissionId = 4, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 5, RoleId = 1, PermissionId = 5, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 6, RoleId = 1, PermissionId = 6, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 7, RoleId = 1, PermissionId = 7, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 8, RoleId = 1, PermissionId = 8, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 9, RoleId = 1, PermissionId = 9, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 10, RoleId = 1, PermissionId = 10, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 11, RoleId = 1, PermissionId = 11, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 12, RoleId = 1, PermissionId = 12, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 13, RoleId = 1, PermissionId = 13, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 14, RoleId = 1, PermissionId = 14, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 15, RoleId = 1, PermissionId = 15, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 16, RoleId = 1, PermissionId = 16, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 17, RoleId = 1, PermissionId = 17, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 18, RoleId = 1, PermissionId = 18, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 19, RoleId = 1, PermissionId = 19, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 20, RoleId = 1, PermissionId = 20, CreatedAt = DateTime.UtcNow },
            new RolePermission() { Id = 21, RoleId = 1, PermissionId = 21, CreatedAt = DateTime.UtcNow }
        );
    }
}
