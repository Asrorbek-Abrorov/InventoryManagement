using Microsoft.EntityFrameworkCore;
using InventoryManagement.DataAccess.EntityConfigurations.Commons;
using InventoryManagement.Domain.Entities.Users;

namespace InventoryManagement.DataAccess.EntityConfigurations.Configurations;

public class PermissionConfiguration : IEntityConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    { }

    public void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Permission>().HasData(
            new Permission { Id = 1, Action = "PostAsync", Controller = "Users", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 2, Action = "PutAsync", Controller = "Users", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 3, Action = "DeleteAsync", Controller = "Users", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 4, Action = "GetAllAsync", Controller = "Users", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 5, Action = "GetAsync", Controller = "Users", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 6, Action = "ChangePasswordAsync", Controller = "Users", CreatedAt = DateTime.UtcNow },

            new Permission { Id = 7, Action = "PostAsync", Controller = "UserRoles", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 8, Action = "PutAsync", Controller = "UserRoles", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 9, Action = "DeleteAsync", Controller = "UserRoles", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 10, Action = "GetAllAsync", Controller = "UserRoles", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 11, Action = "GetAsync", Controller = "UserRoles", CreatedAt = DateTime.UtcNow },

            new Permission { Id = 12, Action = "PostAsync", Controller = "Permissions", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 13, Action = "PutAsync", Controller = "Permissions", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 14, Action = "DeleteAsync", Controller = "Permissions", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 15, Action = "GetAllAsync", Controller = "Permissions", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 16, Action = "GetAsync", Controller = "Permissions", CreatedAt = DateTime.UtcNow },

            new Permission { Id = 17, Action = "PostAsync", Controller = "RolePermissions", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 18, Action = "PutAsync", Controller = "RolePermissions", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 19, Action = "DeleteAsync", Controller = "RolePermissions", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 20, Action = "GetAllAsync", Controller = "RolePermissions", CreatedAt = DateTime.UtcNow },
            new Permission { Id = 21, Action = "GetAsync", Controller = "RolePermissions", CreatedAt = DateTime.UtcNow }
        );
    }
}
