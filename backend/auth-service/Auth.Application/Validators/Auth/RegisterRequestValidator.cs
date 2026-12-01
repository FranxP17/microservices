using Auth.Application.Dtos.Auth;
using FluentValidation;

namespace Auth.Application.Validators.Auth
{
    public class RegisterRequestValidator : AbstractValidator<CreateRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
                .EmailAddress().WithMessage("El correo electrónico no es válido.");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.")
                .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");
            RuleFor(x => x.DisplayName)
                .NotEmpty().WithMessage("El nombre no debe estar vacio.")
                .MaximumLength(100).WithMessage("El nombre debe ser de 100 caracteres.");
        }
    }
}
