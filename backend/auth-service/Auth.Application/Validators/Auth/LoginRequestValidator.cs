using Auth.Application.Dtos.Auth;
using FluentValidation;

namespace Auth.Application.Validators.Auth;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(request => request.Email)
            .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
            .EmailAddress().WithMessage("El correo electrónico no es válido.")
            .MaximumLength(150).WithMessage("El correo electrónico supera el máximo permitido.");

        RuleFor(request => request.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .MaximumLength(72).WithMessage("La contraseña supera el máximo permitido.")
            .Must(password => password is null || System.Text.Encoding.UTF8.GetByteCount(password) <= 72)
            .WithMessage("La contraseña supera el máximo permitido.");
    }
}
