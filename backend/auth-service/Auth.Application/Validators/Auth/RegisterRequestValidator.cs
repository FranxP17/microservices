using Auth.Application.Dtos.Auth;
using FluentValidation;

namespace Auth.Application.Validators.Auth
{
    public class RegisterRequestValidator : AbstractValidator<CreateRequestDto>
    {
        public RegisterRequestValidator()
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
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre no debe estar vacio.")
                .MaximumLength(100).WithMessage("El nombre debe ser de 100 caracteres.");
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("El nombre de usuario no debe estar vacio.")
                .MaximumLength(50).WithMessage("El nombre de usuario debe ser de 50 caracteres.");
            RuleFor(x => x.AvatarUrl)
                .MaximumLength(2048).When(x => !string.IsNullOrWhiteSpace(x.AvatarUrl));
        }
    }
}
