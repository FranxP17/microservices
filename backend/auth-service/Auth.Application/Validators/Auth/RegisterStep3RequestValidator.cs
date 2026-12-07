using Auth.Application.Dtos.Auth;
using FluentValidation;

namespace Auth.Application.Validators.Auth
{
    public class RegisterStep3RequestValidator : AbstractValidator<RegisterStep3RequestDto>
    {
        public RegisterStep3RequestValidator()
        {
            RuleFor(x => x.RegistrationId)
                .NotEmpty().WithMessage("El registrationId es obligatorio.");

            RuleFor(x => x.Theme)
                .NotEmpty().WithMessage("El tema es obligatorio.")
                .MaximumLength(50).WithMessage("El tema no puede superar 50 caracteres.");

            RuleFor(x => x.Accent)
                .NotEmpty().WithMessage("El accent es obligatorio.")
                .MaximumLength(50).WithMessage("El accent no puede superar 50 caracteres.");

            RuleFor(x => x.Ajuste)
                .NotEmpty().WithMessage("El ajuste es obligatorio.")
                .MaximumLength(100).WithMessage("El ajuste no puede superar 100 caracteres.");
        }
    }
}
