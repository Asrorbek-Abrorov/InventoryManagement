using InventoryManagement.Domain.Commons;
using InventoryManagement.Domain.Entities.Users;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Domain.Entities.Inventories;

public class Inventory : Auditable
{
    public string Title { get; set; }
    public string Description { get; set; }

    public long UserId { get; set; }
    public User User { get; set; }
    public ICollection<FieldDefinition> Fields { get; set; }
    public ICollection<Item> Items { get; set; }
}
