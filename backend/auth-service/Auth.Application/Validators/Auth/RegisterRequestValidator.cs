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
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre no debe estar vacio.")
                .MaximumLength(100).WithMessage("El nombre debe ser de 100 caracteres.");
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("El nombre de usuario no debe estar vacio.")
                .MaximumLength(50).WithMessage("El nombre de usuario debe ser de 50 caracteres.");
        }
    }
}
