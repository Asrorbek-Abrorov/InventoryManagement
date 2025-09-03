using FluentValidation;
using InventoryManagement.Service.Extensions;
using InventoryManagement.WebApi.Models.Accounts;

namespace InventoryManagement.WebApi.Validators.Accounts;

public class SendCodeModelValidator : AbstractValidator<SendCodeModel>
{
    public SendCodeModelValidator()
    {

        RuleFor(sc => sc.Phone)
            .NotNull()
            .WithMessage(sc => $"{nameof(sc.Phone)} is not specified");

        RuleFor(sc => sc.Phone)
            .Must(ValidationHelper.IsPhoneValid);
    }
}