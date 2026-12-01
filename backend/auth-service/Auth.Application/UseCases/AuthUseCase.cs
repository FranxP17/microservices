using Auth.Application.Dtos.Auth;
using Auth.Application.Ports.In;
using Auth.Domain.Entities;
using Auth.Domain.Exceptions;
using Auth.Domain.Ports.Out;
using Auth.Domain.ValueObjects;
using FluentValidation;

namespace Auth.Application.UseCases
{
    public class AuthUseCase(IUserRespository userRespository, IRevokedTokenRepository revokedTokenRepository, IPasswordHasher passwordHasher, IJwtService jwtService, IValidator<CreateRequest> validator, IRoleRepository roleRepository, IStatuRepository statuRepository) : IAuthUseCase
    {
        private readonly IUserRespository _userRespository = userRespository;
        private readonly IRevokedTokenRepository _revokedTokenRepository = revokedTokenRepository;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;
        private readonly IJwtService _jwtService = jwtService;
        private readonly IStatuRepository _statuRepository = statuRepository;
        private readonly IRoleRepository _roleRepository = roleRepository;
        private readonly IValidator<CreateRequest> _validator = validator;

        public async Task<string> ExecuteCreateAsync(CreateRequest request)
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
            var role = await _roleRepository.GetByIdAsync(2);
            var status = await _statuRepository.GetByIdAsync(1);

            var response = new User
                (
                    Guid.NewGuid(),
                    request.Name,
                    request.Username,
                    email.Value,
                    passwordHash,
                    false,
                    request.AvatarUrl,
                    false,
                    request.Tel.ToString(),
                    role?.Id ?? 0,
                    status?.Id ?? 0,
                    DateTime.UtcNow,
                    DateTime.UtcNow
                );

            await _userRespository.AddAsync(response);
            return "Usuario creado correctamente.";
        }

        public async Task<LoginResponse> ExecuteLoginAsync(LoginRequest request)
        {
            var email = new Email(request.Email);
            
            var user = await _userRespository.GetByEmailAsync(email.Value)
                ?? throw new InvalidPasswordException("Credenciales inválidas");

            if (user.StatusId == 5)
            {
                throw new UserBlockedException("El usuario esta bloqueado");
            }

            var validPassword = await _passwordHasher.VerifyPasswordAsync(request.Password, user.Password);
            if (!validPassword) throw new InvalidPasswordException("Credenciales inválidas");


            var accessToken = _jwtService.GenerateAccessToken(user);

            return new LoginResponse
            {
                UserId = user.Id,
                Name = user.Name ?? string.Empty,
                Email = email.Value,
                Role = user.RoleId.ToString(),
                AccessToken = accessToken
            };
        }

        public async Task<string> ExecuteLogoutAsync(Guid userId, Guid tokenId, DateTime expiresAt)
        {
            var revokedAt = DateTime.UtcNow;
            var revokedToken = new RevokedToken(
                tokenId,
                userId,
                revokedAt,
                expiresAt
            );

            await _revokedTokenRepository.AddAsync(revokedToken);

            return "Sesión cerrada correctamente.";
        }
    }
}
