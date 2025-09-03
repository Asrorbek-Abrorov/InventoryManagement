using InventoryManagement.DataAccess.Contexts;
using InventoryManagement.DataAccess.Repositories;
using InventoryManagement.Domain.Entities.Inventories;
using InventoryManagement.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore.Storage;


namespace InventoryManagement.DataAccess.UniteOfWorks;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext context;
    public IRepository<User> Users { get; }
    public IRepository<UserRole> UserRoles { get; }
    public IRepository<Permission> Permissions { get; }
    public IRepository<RolePermission> RolePermissions { get; }
    public IRepository<Inventory> Inventories { get; }
    public IRepository<FieldDefinition> FieldDefinitions { get; }
    public IRepository<Item> Items { get; }
    public IRepository<ItemFieldValue> ItemFieldValues { get; }
    private IDbContextTransaction transaction;

    public UnitOfWork(AppDbContext context)
    {
        this.context = context;
        Users = new Repository<User>(this.context);
        UserRoles = new Repository<UserRole>(this.context);
        Permissions = new Repository<Permission>(this.context);
        RolePermissions = new Repository<RolePermission>(this.context);
        Inventories = new Repository<Inventory>(this.context);
        FieldDefinitions = new Repository<FieldDefinition>(this.context);
        Items = new Repository<Item>(this.context);
        ItemFieldValues = new Repository<ItemFieldValue>(this.context);
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public async ValueTask<bool> SaveAsync()
    {
        return await context.SaveChangesAsync() > 0;
    }

    public async ValueTask BeginTransactionAsync()
    {
        transaction = await this.context.Database.BeginTransactionAsync();
    }

    public async ValueTask CommitTransactionAsync()
    {
        await transaction.CommitAsync();
    }
}