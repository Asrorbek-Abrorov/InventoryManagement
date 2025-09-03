using FluentValidation;
using InventoryManagement.Service.Extensions;
using InventoryManagement.WebApi.Models.Accounts;

namespace InventoryManagement.WebApi.Validators.Accounts;

public class ConfirmCodeModelValidator : AbstractValidator<ConfirmCodeModel>
{
    public ConfirmCodeModelValidator()
    {
        RuleFor(cc => cc.Code)
            .NotNull()
            .WithMessage(cc => $"{nameof(cc.Code)} is not specified");

        RuleFor(cc => cc.Phone)
            .Must(ValidationHelper.IsPhoneValid);
    }
}
