using Auth.Application.Dtos.Admin;
using FluentValidation;

namespace Auth.Application.Validators.Admin;

public sealed class ChangeRoleRequestValidator : AbstractValidator<ChangeRolRequestDto>
{
    public ChangeRoleRequestValidator()
    {
        RuleFor(request => request.Role).InclusiveBetween(1, 3)
            .WithMessage("El rol seleccionado no es válido.");
    }
}
