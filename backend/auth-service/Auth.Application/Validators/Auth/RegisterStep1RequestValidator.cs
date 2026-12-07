using Auth.Application.Dtos.Auth;
using FluentValidation;

namespace Auth.Application.Validators.Auth
{
    public class RegisterStep1RequestValidator : AbstractValidator<RegisterStep1RequestDto>
    {
        public RegisterStep1RequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
                .EmailAddress().WithMessage("El correo electrónico no es válido.")
                .MaximumLength(150).WithMessage("El correo electrónico supera el máximo permitido.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.")
                .MinimumLength(12).WithMessage("La contraseña debe tener al menos 12 caracteres.")
                .MaximumLength(72).WithMessage("La contraseña no puede superar 72 caracteres.")
                .Must(password => System.Text.Encoding.UTF8.GetByteCount(password) <= 72)
                .WithMessage("La contraseña no puede superar 72 bytes.");
        }
    }
}
