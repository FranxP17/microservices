using Auth.Application.Dtos.Auth;
using FluentValidation;

namespace Auth.Application.Validators.Auth
{
    public class RegisterStep2RequestValidator : AbstractValidator<RegisterStep2RequestDto>
    {
        public RegisterStep2RequestValidator()
        {
            RuleFor(x => x.RegistrationId)
                .NotEmpty().WithMessage("El registrationId es obligatorio.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre no debe estar vacío.")
                .MaximumLength(100).WithMessage("El nombre debe ser de 100 caracteres.");

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("El nombre de usuario no debe estar vacío.")
                .MaximumLength(50).WithMessage("El nombre de usuario debe ser de 50 caracteres.");

            RuleFor(x => x.Tel)
                .GreaterThan(0).WithMessage("El teléfono debe ser válido.");

            RuleFor(x => x.AvatarUrl)
                .MaximumLength(2048).When(x => !string.IsNullOrWhiteSpace(x.AvatarUrl));
        }
    }
}
