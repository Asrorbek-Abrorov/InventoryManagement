using InventoryManagement.Domain.Commons;
using InventoryManagement.Domain.Entities.Users;

namespace InventoryManagement.Domain.Entities.Inventories;

public class Item : Auditable
{
    public string CustomInventoryNumber { get; set; } // Custom ID (e.g., LAP-0001)

    // References
    public long UserId { get; set; }
    public User User { get; set; }
    public long InventoryId { get; set; }
    public Inventory Inventory { get; set; }

    public ICollection<ItemFieldValue> FieldValues { get; set; }
}
