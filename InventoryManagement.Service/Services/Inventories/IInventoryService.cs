using global::InventoryManagement.Domain.Entities.Inventories;
using global::InventoryManagement.Service.Configurations;
using InventoryManagement.DataAccess.UniteOfWorks;
using InventoryManagement.Domain.Entities.Inventories;
using InventoryManagement.Service.Configurations;
using InventoryManagement.Service.Exceptions;
using InventoryManagement.Service.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryManagement.Service.Services.Inventories;

public interface IInventoryService
{
    ValueTask<Inventory> CreateAsync(Inventory inventory);
    ValueTask<Inventory> UpdateAsync(long id, Inventory inventory);
    ValueTask<bool> DeleteAsync(long id);
    ValueTask<Inventory> GetByIdAsync(long id);
    ValueTask<IEnumerable<Inventory>> GetAllAsync(PaginationParams @params, Filter filter, string search = null);

    ValueTask<Item> AddItemAsync(long inventoryId, Item item, Dictionary<long, string> fieldValues);
    ValueTask<Item> UpdateItemAsync(long itemId, Item item, Dictionary<long, string> fieldValues);
    ValueTask<bool> RemoveItemAsync(long itemId);
    ValueTask<Item> GetItemByIdAsync(long itemId);
    ValueTask<IEnumerable<Item>> GetItemsByInventoryIdAsync(long inventoryId, PaginationParams @params, Filter filter);
}
