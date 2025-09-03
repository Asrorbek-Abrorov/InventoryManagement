using System.Security;
using InventoryManagement.Domain.Commons;

namespace InventoryManagement.Domain.Entities.Users;

public class UserRole : Auditable
{
    public string Name { get; set; }
}