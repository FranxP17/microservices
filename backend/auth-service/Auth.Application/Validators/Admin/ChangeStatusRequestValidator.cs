using Auth.Application.Dtos.Admin;
using FluentValidation;

namespace Auth.Application.Validators.Admin;

public sealed class ChangeStatusRequestValidator : AbstractValidator<ChangeStatusRequestDto>
{
    public ChangeStatusRequestValidator()
    {
        RuleFor(request => request.Status).GreaterThan(0)
            .WithMessage("El estado seleccionado no es válido.");
    }
}
