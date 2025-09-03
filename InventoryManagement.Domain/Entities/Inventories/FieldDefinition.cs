using InventoryManagement.Domain.Commons;
using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Domain.Entities.Inventories;

public class FieldDefinition : Auditable
{
    public string Name { get; set; }   // e.g., "Model"
    public FieldType FieldType { get; set; }  // String, Number, Date, Boolean, Dropdown
    public bool IsRequired { get; set; }

    // Reference to which inventory it belongs
    public long InventoryId { get; set; }
    public Inventory Inventory { get; set; }
}
