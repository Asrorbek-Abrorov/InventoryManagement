using InventoryManagement.DataAccess.Repositories;
using InventoryManagement.Domain.Entities.Inventories;
using InventoryManagement.Domain.Entities.Users;

namespace InventoryManagement.DataAccess.UniteOfWorks;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<UserRole> UserRoles { get; }
    IRepository<Permission> Permissions { get; }
    IRepository<RolePermission> RolePermissions { get; }
    IRepository<Inventory> Inventories { get; }
    IRepository<FieldDefinition> FieldDefinitions { get; }
    IRepository<Item> Items { get; }
    IRepository<ItemFieldValue> ItemFieldValues { get; }
    ValueTask<bool> SaveAsync();
    ValueTask BeginTransactionAsync();
    ValueTask CommitTransactionAsync();
}
