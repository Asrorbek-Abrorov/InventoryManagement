using InventoryManagement.Service.Services.Permissions;
using InventoryManagement.Service.Services.RolePermissions;
using InventoryManagement.Service.Services.UserRoles;
using InventoryManagement.Service.Services.Users;

namespace InventoryManagement.WebApi.Helpers;

public static class InjectHelper
{
    public static IUserService UserService;
    public static IUserRoleService UserRoleService;
    public static IPermissionService PermissionService;
    public static IRolePermissionService RolePermissionService;
}
