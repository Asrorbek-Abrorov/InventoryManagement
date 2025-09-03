using InventoryManagement.Domain.Commons;

namespace InventoryManagement.Domain.Entities.Inventories;

public class ItemFieldValue : Auditable
{
    // Which field this value is for
    public long FieldDefinitionId { get; set; }
    public FieldDefinition FieldDefinition { get; set; }

    // Which item this belongs to
    public long ItemId { get; set; }
    public Item Item { get; set; }

    // Values are stored as string (convert when needed)
    public string Value { get; set; }
}
