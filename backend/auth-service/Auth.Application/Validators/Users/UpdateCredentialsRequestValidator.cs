using Auth.Application.Dtos.Users;
using FluentValidation;
using System.Text;

namespace Auth.Application.Validators.Users;

public sealed class UpdateCredentialsRequestValidator : AbstractValidator<UpdateCredentialsRequestDto>
{
    public UpdateCredentialsRequestValidator()
    {
        RuleFor(request => request.Name).MaximumLength(100).When(request => request.Name is not null);
        RuleFor(request => request.Email)
            .EmailAddress().MaximumLength(150)
            .When(request => !string.IsNullOrWhiteSpace(request.Email));
        RuleFor(request => request.Password)
            .MinimumLength(12).MaximumLength(72)
            .Must(password => password is null || Encoding.UTF8.GetByteCount(password) <= 72)
            .WithMessage("La contraseña no puede superar 72 bytes.")
            .When(request => !string.IsNullOrWhiteSpace(request.Password));
        RuleFor(request => request.Tel).MaximumLength(30).When(request => request.Tel is not null);
        RuleFor(request => request.AvatarUrl).MaximumLength(2048).When(request => request.AvatarUrl is not null);
    }
}
