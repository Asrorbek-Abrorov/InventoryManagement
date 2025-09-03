using InventoryManagement.WebApi.Models.Permissions;
using InventoryManagement.WebApi.Models.UserRoles;

namespace InventoryManagement.WebApi.Models.RolePermissions;

public class RolePermissionViewModel
{
    public long Id { get; set; }
    public UserRoleViewModel Role { get; set; }
    public PermissionViewModel Permission { get; set; }
}