using Microsoft.EntityFrameworkCore;
using InventoryManagement.DataAccess.EntityConfigurations.Commons;
using InventoryManagement.Domain.Entities.Users;

namespace InventoryManagement.DataAccess.EntityConfigurations.Configurations;

public class UserRoleConfiguration : IEntityConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    { }

    public void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserRole>().HasData(
            new UserRole { Id = 1, Name = "Admin", CreatedAt = DateTime.UtcNow },
            new UserRole { Id = 2, Name = "User", CreatedAt = DateTime.UtcNow },
            new UserRole { Id = 3, Name = "Blocked", CreatedAt = DateTime.UtcNow });
    }
}
