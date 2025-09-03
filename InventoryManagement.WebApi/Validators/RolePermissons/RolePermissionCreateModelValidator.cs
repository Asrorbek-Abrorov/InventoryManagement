using FluentValidation;
using InventoryManagement.WebApi.Models.RolePermissions;

namespace InventoryManagement.WebApi.Validators.RolePermissons;

public class RolePermissionCreateModelValidator : AbstractValidator<RolePermissionCreateModel>
{
    public RolePermissionCreateModelValidator()
    {
        RuleFor(rolePermission => rolePermission.RoleId)
            .NotNull()
            .WithMessage(rolePermission => $"{nameof(rolePermission.RoleId)} is not specified");

        RuleFor(rolePermission => rolePermission.PermissionId)
            .NotNull()
            .WithMessage(rolePermission => $"{nameof(rolePermission.PermissionId)} is not specified");
    }
}