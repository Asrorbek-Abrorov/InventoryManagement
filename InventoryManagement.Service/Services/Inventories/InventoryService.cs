using InventoryManagement.DataAccess.UniteOfWorks;
using InventoryManagement.Domain.Entities.Inventories;
using InventoryManagement.Service.Configurations;
using InventoryManagement.Service.Exceptions;
using InventoryManagement.Service.Extensions;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Service.Services.Inventories;

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public InventoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    #region Inventory CRUD

    public async ValueTask<Inventory> CreateAsync(Inventory inventory)
    {
        var existInventory = await _unitOfWork.Inventories.SelectAsync(i => i.Title == inventory.Title && !i.IsDeleted);
        if (existInventory is not null)
            throw new AlreadyExistException($"An inventory with this title already exists: {inventory.Title}");

        inventory.UserId = HttpContextHelper.UserId;
        inventory.CreatedByUserId = HttpContextHelper.UserId;

        var createdInventory = await _unitOfWork.Inventories.InsertAsync(inventory);

        foreach (var field in inventory.Fields ?? new List<FieldDefinition>())
        {
            field.InventoryId = createdInventory.Id;    
            field.CreatedByUserId = HttpContextHelper.UserId;
            await _unitOfWork.FieldDefinitions.InsertAsync(field);
        }

        await _unitOfWork.SaveAsync();
        return createdInventory;
    }

    public async ValueTask<Inventory> UpdateAsync(long id, Inventory inventory)
    {
        var existInventory = await _unitOfWork.Inventories.SelectAsync(
            expression: i => i.Id == id && !i.IsDeleted,
            includes: ["Fields"]) ??
            throw new NotFoundException($"Inventory not found with ID={id}");

        existInventory.Title = inventory.Title;
        existInventory.Description = inventory.Description;
        existInventory.UpdatedByUserId = HttpContextHelper.UserId;

        await _unitOfWork.Inventories.UpdateAsync(existInventory);
        await _unitOfWork.SaveAsync();

        return existInventory;
    }

    public async ValueTask<bool> DeleteAsync(long id)
    {
        var existInventory = await _unitOfWork.Inventories.SelectAsync(i => i.Id == id && !i.IsDeleted)
            ?? throw new NotFoundException($"Inventory not found with ID={id}");

        existInventory.DeletedByUserId = HttpContextHelper.UserId;
        await _unitOfWork.Inventories.DeleteAsync(existInventory);
        await _unitOfWork.SaveAsync();

        return true;
    }

    public async ValueTask<Inventory> GetByIdAsync(long id)
    {
        var inventory = await _unitOfWork.Inventories.SelectAsync(
            expression: i => i.Id == id && !i.IsDeleted,
            includes: ["Fields", "Items"])
            ?? throw new NotFoundException($"Inventory not found with ID={id}");

        return inventory;
    }

    public async ValueTask<IEnumerable<Inventory>> GetAllAsync(PaginationParams @params, Filter filter, string search = null)
    {
        var inventories = _unitOfWork.Inventories
            .SelectAsQueryable(expression: i => !i.IsDeleted, includes: ["Fields", "Items"], isTracked: false)
            .OrderBy(filter);

        if (!string.IsNullOrEmpty(search))
            inventories = inventories.Where(i => i.Title.Contains(search, StringComparison.OrdinalIgnoreCase));

        return await inventories.ToPaginateAsQueryable(@params).ToListAsync();
    }

    #endregion

    #region Item Management

    public async ValueTask<Item> AddItemAsync(long inventoryId, Item item, Dictionary<long, string> fieldValues)
    {
        var inventory = await _unitOfWork.Inventories.SelectAsync(
            expression: i => i.Id == inventoryId && !i.IsDeleted,
            includes: ["Fields"])
            ?? throw new NotFoundException($"Inventory not found with ID={inventoryId}");

        item.InventoryId = inventoryId;
        item.UserId = HttpContextHelper.UserId;
        item.CreatedByUserId = HttpContextHelper.UserId;

        var createdItem = await _unitOfWork.Items.InsertAsync(item);
        await _unitOfWork.SaveAsync();

        foreach (var fieldValue in fieldValues)
        {
            var fieldDef = inventory.Fields.FirstOrDefault(f => f.Id == fieldValue.Key);
            if (fieldDef == null)
                throw new ArgumentIsNotValidException($"FieldDefinition with ID={fieldValue.Key} does not belong to this inventory.");

            var itemFieldValue = new ItemFieldValue
            {
                ItemId = createdItem.Id,
                FieldDefinitionId = fieldValue.Key,
                Value = fieldValue.Value,
                CreatedByUserId = HttpContextHelper.UserId
            };

            await _unitOfWork.ItemFieldValues.InsertAsync(itemFieldValue);
        }

        await _unitOfWork.SaveAsync();
        return createdItem;
    }

    public async ValueTask<Item> UpdateItemAsync(long itemId, Item item, Dictionary<long, string> fieldValues)
    {
        var existItem = await _unitOfWork.Items.SelectAsync(
            expression: i => i.Id == itemId && !i.IsDeleted,
            includes: ["FieldValues", "Inventory.Fields"])
            ?? throw new NotFoundException($"Item not found with ID={itemId}");

        existItem.CustomInventoryNumber = item.CustomInventoryNumber;
        existItem.UpdatedByUserId = HttpContextHelper.UserId;

        await _unitOfWork.Items.UpdateAsync(existItem);

        // Update or add new field values
        foreach (var fieldValue in fieldValues)
        {
            var fieldDef = existItem.Inventory.Fields.FirstOrDefault(f => f.Id == fieldValue.Key);
            if (fieldDef == null)
                throw new ArgumentIsNotValidException($"FieldDefinition with ID={fieldValue.Key} does not exist in this inventory.");

            var existingFieldValue = existItem.FieldValues.FirstOrDefault(fv => fv.FieldDefinitionId == fieldValue.Key);

            if (existingFieldValue != null)
            {
                existingFieldValue.Value = fieldValue.Value;
                existingFieldValue.UpdatedByUserId = HttpContextHelper.UserId;
                await _unitOfWork.ItemFieldValues.UpdateAsync(existingFieldValue);
            }
            else
            {
                var newItemFieldValue = new ItemFieldValue
                {
                    ItemId = itemId,
                    FieldDefinitionId = fieldValue.Key,
                    Value = fieldValue.Value,
                    CreatedByUserId = HttpContextHelper.UserId
                };
                await _unitOfWork.ItemFieldValues.InsertAsync(newItemFieldValue);
            }
        }

        await _unitOfWork.SaveAsync();
        return existItem;
    }

    public async ValueTask<bool> RemoveItemAsync(long itemId)
    {
        var existItem = await _unitOfWork.Items.SelectAsync(i => i.Id == itemId && !i.IsDeleted)
            ?? throw new NotFoundException($"Item not found with ID={itemId}");

        existItem.DeletedByUserId = HttpContextHelper.UserId;
        await _unitOfWork.Items.DeleteAsync(existItem);
        await _unitOfWork.SaveAsync();

        return true;
    }

    public async ValueTask<Item> GetItemByIdAsync(long itemId)
    {
        var item = await _unitOfWork.Items.SelectAsync(
            expression: i => i.Id == itemId && !i.IsDeleted,
            includes: ["Inventory", "FieldValues.FieldDefinition"])
            ?? throw new NotFoundException($"Item not found with ID={itemId}");

        return item;
    }

    public async ValueTask<IEnumerable<Item>> GetItemsByInventoryIdAsync(long inventoryId, PaginationParams @params, Filter filter)
    {
        var items = _unitOfWork.Items
            .SelectAsQueryable(expression: i => i.InventoryId == inventoryId && !i.IsDeleted,
                includes: ["FieldValues.FieldDefinition"],
                isTracked: false)
            .OrderBy(filter);

        return await items.ToPaginateAsQueryable(@params).ToListAsync();
    }

    #endregion
}
