using Auth.Domain.Common;
using Auth.Domain.Enums;
using Auth.Domain.ValueObjects;

namespace Auth.Domain.Entities;

public sealed class Registration : BaseEntity<Guid>
{
    public FullName FullName { get; private set; } = null!;

    public Email Email { get; private set; } = null!;

    public PhoneNumber? PhoneNumber { get; private set; }

    public DateOnly? BirthDate { get; private set; }

    public string? Country { get; private set; }

    public string? PasswordHash { get; private set; }

    public bool AcceptedTerms { get; private set; }

    public RegistrationStatus Status { get; private set; }

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private Registration(Guid id) : base(id)
    {
    }

    public static Registration Create(
        FullName fullName,
        Email email,
        DateTime expiresAtUtc)
    {
        if (expiresAtUtc.Kind != DateTimeKind.Utc ||
            expiresAtUtc <= DateTime.UtcNow)
        {
            throw new ArgumentException(
                "La fecha de expiración debe ser futura y UTC.");
        }

        return new Registration(id: Guid.NewGuid())
        {
            FullName = fullName,
            Email = email,
            Status = RegistrationStatus.PENDINGSTEP2,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = expiresAtUtc
        };
    }

    public void CompleteStep2(
        PhoneNumber phoneNumber,
        DateOnly birthDate,
        string country)
    {
        EnsureCanContinue(RegistrationStatus.PENDINGSTEP2);

        if (birthDate > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException(
                "La fecha de nacimiento no puede ser futura.");

        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException(
                "El país es obligatorio.");

        PhoneNumber = phoneNumber;
        BirthDate = birthDate;
        Country = country.Trim();

        Status = RegistrationStatus.PENDINGSTEP3;
    }

    public void CompleteStep3(
        string passwordHash,
        bool acceptedTerms)
    {
        EnsureCanContinue(RegistrationStatus.PENDINGSTEP3);

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException(
                "El hash de la contraseña es obligatorio.");

        if (!acceptedTerms)
            throw new ArgumentException(
                "Debes aceptar los términos y condiciones.");

        PasswordHash = passwordHash;
        AcceptedTerms = acceptedTerms;

        Status = RegistrationStatus.PENDINGCOMPLETION;
    }

    public void MarkAsCompleted()
    {
        EnsureCanContinue(RegistrationStatus.PENDINGCOMPLETION);

        Status = RegistrationStatus.COMPLETED;
    }

    public void EnsureCanContinue(RegistrationStatus expectedStatus)
    {
        if (Status == RegistrationStatus.COMPLETED)
            throw new InvalidOperationException(
                "El registro ya fue completado.");

        if (DateTime.UtcNow >= ExpiresAtUtc)
        {
            Status = RegistrationStatus.EXPIRED;

            throw new InvalidOperationException(
                "El registro ha expirado.");
        }

        if (Status != expectedStatus)
            throw new InvalidOperationException(
                "No puedes avanzar a este paso del registro.");
    }
}
