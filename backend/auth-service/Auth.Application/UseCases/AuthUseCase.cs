using Auth.Application.Dtos.Auth;
using Auth.Application.Dtos.Users;
using Auth.Application.Ports.In;
using Auth.Domain.Entities;
using Auth.Domain.Enums;
using Auth.Domain.Exceptions;
using Auth.Domain.Ports.Out;
using Auth.Domain.ValueObjects;
using FluentValidation;

namespace Auth.Application.UseCases
{
    public class AuthUseCase(IUserRespository userRespository, IRevokedTokenRepository revokedTokenRepository, IPasswordHasher passwordHasher, IJwtService jwtService, IValidator<CreateRequest> validator) : IAuthUseCase
    {
        private readonly IUserRespository _userRespository = userRespository;
        private readonly IRevokedTokenRepository _revokedTokenRepository = revokedTokenRepository;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;
        private readonly IJwtService _jwtService = jwtService;
        private readonly IValidator<CreateRequest> _validator = validator;

        public async Task<UserResponse> ExecuteCreateAsync(CreateRequest request)
        {
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
            {
                throw new ValidationException(validation.Errors);
            }

            var user = await _userRespository.ExistByEmailUserAsync(request.Email);
            if (user) throw new UserAlreadyExistsException("El usuario ya existe");
            var email = new Email(request.Email);
            var passwordHash = _passwordHasher.HashPassword(request.Password);

            var response = new User
                (
                    Guid.NewGuid(),
                    email.Value,
                    passwordHash,
                    request.DisplayName,
                    "",
                    false,
                    request.Tel.ToString(),
                    Role.JOYENT,
                    Status.ACTIVE,
                    DateTime.Now,
                    DateTime.Now
                );

            await _userRespository.AddAsync(response);
            return new UserResponse
            {
                Message = "Usuario creado correctamente.",
            };
        }

        public async Task<LoginResponse> ExecuteLoginAsync(LoginRequest request)
        {
            var email = new Email(request.Email);
            
            var user = await _userRespository.GetByEmailAsync(email.Value)
                ?? throw new InvalidPasswordException("Credenciales inválidas");

            if (user.Status == Status.BLOCKED)
            {
                throw new UserBlockedException("El usuario esta bloqueado");
            }

            var validPassword = await _passwordHasher.VerifyPasswordAsync(request.Password, user.Password);
            if (!validPassword) throw new InvalidPasswordException("Credenciales inválidas");


            var accessToken = _jwtService.GenerateAccessToken(user);

            return new LoginResponse
            {
                UserId = user.Id,
                Name = user.DisplayName ?? string.Empty,
                Email = email,
                Role = user.Role.ToString(),
                AccessToken = accessToken
            };
        }

        public async Task<UserResponse> ExecuteLogoutAsync(Guid userId, Guid tokenId, DateTime expiresAt)
        {
            var revokedAt = DateTime.UtcNow;
            var revokedToken = new RevokedToken(
                tokenId,
                userId,
                revokedAt,
                expiresAt
            );

            await _revokedTokenRepository.AddAsync(revokedToken);

            return new UserResponse
            {
                Message = "Sesión cerrada correctamente."
            };
        }
    }
}
