using Auth.Application.Dtos.Auth;
using FluentValidation;

namespace Auth.Application.Validators.Auth;

public sealed class EmailRequestValidator : AbstractValidator<EmailRequestDto>
{
    public EmailRequestValidator()
    {
        RuleFor(request => request.Email)
            .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
            .EmailAddress().WithMessage("El correo electrónico no es válido.")
            .MaximumLength(150).WithMessage("El correo electrónico supera el máximo permitido.");
    }
}
