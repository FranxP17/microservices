using Auth.Application.Dtos.Auth;
using Auth.Application.Ports.In;
using Auth.Application.Ports.Out;
using Auth.Domain.Entities;
using Auth.Domain.Enums;
using Auth.Domain.Exceptions;
using Auth.Domain.Ports.Out;
using Auth.Domain.ValueObjects;

namespace Auth.Application.UseCases
{
    public class AuthUseCase(IUserRespository userRespository, IRevokedTokenRepository revokedTokenRepository, IPasswordHasher passwordHasher, IJwtService jwtService, IRoleRepository roleRepository, IStatuRepository statuRepository, IRefreshTokenRepository refreshTokenRepository, IUserSessionRepository userSessionRepository, IRegistrationDraftRepository registrationDraftRepository, IUserPreferenceRepository userPreferenceRepository) : IAuthUseCase
    {
        private readonly IUserRespository _userRespository = userRespository;
        private readonly IRevokedTokenRepository _revokedTokenRepository = revokedTokenRepository;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;
        private readonly IJwtService _jwtService = jwtService;
        private readonly IStatuRepository _statuRepository = statuRepository;
        private readonly IRoleRepository _roleRepository = roleRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository = refreshTokenRepository;
        private readonly IUserSessionRepository _userSessionRepository = userSessionRepository;
        private readonly IRegistrationDraftRepository _registrationDraftRepository = registrationDraftRepository;
        private readonly IUserPreferenceRepository _userPreferenceRepository = userPreferenceRepository;

        public async Task<string> ExecuteCreateAsync(CreateRequestDto request)
        {
            var email = new Email(request.Email);
            var user = await _userRespository.ExistByEmailUserAsync(email.Value);
            if (user) throw new UserAlreadyExistsException("El usuario ya existe");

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

        public async Task<RegisterStep1ResponseDto> ExecuteRegisterStep1Async(RegisterStep1RequestDto request)
        {
            var email = new Email(request.Email);
            var userExists = await _userRespository.ExistByEmailUserAsync(email.Value);
            if (userExists) throw new UserAlreadyExistsException("El usuario ya existe");

            var role = await _roleRepository.GetByIdAsync(2);
            var status = await _statuRepository.GetByIdAsync(1);
            var now = DateTime.UtcNow;
            var user = new User
            (
                Guid.NewGuid(),
                string.Empty,
                email.Value.Length > 50 ? email.Value[..30] : email.Value,
                email.Value,
                _passwordHasher.HashPassword(request.Password),
                false,
                null,
                false,
                null,
                role?.Id ?? 0,
                status?.Id ?? 0,
                now,
                now
            );

            await _userRespository.AddAsync(user);

            var draft = new RegistrationDraft(
                Guid.NewGuid(),
                user.Id,
                1,
                false,
                now,
                now
            );

            await _registrationDraftRepository.AddAsync(draft);

            return new RegisterStep1ResponseDto
            {
                RegistrationId = draft.Id,
                CurrentStep = 1,
                Message = "Paso 1 completado correctamente."
            };
        }

        public async Task<string> ExecuteRegisterStep2Async(RegisterStep2RequestDto request)
        {
            var draft = await _registrationDraftRepository.GetByIdAsync(request.RegistrationId)
                ?? throw new InvalidParameterException("Registro de pasos no encontrado.");

            if (draft.Completed)
                throw new InvalidParameterException("El registro ya fue completado.");

            var user = await _userRespository.GetByIdSync(draft.User_id)
                ?? throw new InvalidParameterException("Usuario del registro no encontrado.");

            user.UpdateDisplayName(request.Name);
            user.UpdateUsername(request.Username);
            user.UpdateTel(request.Tel.ToString());

            if (!string.IsNullOrWhiteSpace(request.AvatarUrl))
            {
                user.UpdateAvatarUrl(request.AvatarUrl);
            }

            await _userRespository.UpdateAsync(user);

            draft.CurrentStep = 2;
            draft.Touch();

            await _registrationDraftRepository.UpdateAsync(draft);

            return "Paso 2 completado correctamente.";
        }

        public async Task<string> ExecuteRegisterStep3Async(RegisterStep3RequestDto request)
        {
            var draft = await _registrationDraftRepository.GetByIdAsync(request.RegistrationId)
                ?? throw new InvalidParameterException("Registro de pasos no encontrado.");

            if (draft.Completed)
                throw new InvalidParameterException("El registro ya fue completado.");

            if (draft.CurrentStep < 2)
                throw new InvalidParameterException("Debes completar el paso 2 antes de finalizar.");

            var user = await _userRespository.GetByIdSync(draft.User_id)
                ?? throw new InvalidParameterException("Usuario del registro no encontrado.");

            if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Username))
                throw new InvalidParameterException("Faltan datos personales para finalizar el registro.");

            var now = DateTime.UtcNow;

            await _userPreferenceRepository.AddAsync(new UserPreference(
                Guid.NewGuid(),
                user.Id,
                request.Theme,
                request.Accent,
                request.Ajuste,
                now,
                now
            ));

            draft.Completed = true;
            draft.CurrentStep = 3;
            draft.Touch();

            await _registrationDraftRepository.DeleteAsync(draft);

            return "Registro completado correctamente.";
        }

        public async Task<(string Email, string Username)> ExecuteEmailAsync(EmailRequestDto request)
        {
            var email1 = new Email(request.Email);
            var user = await _userRespository.GetByEmailAsync(email1.Value)
                ?? throw new InvalidPasswordException("Credenciales inválidas");

            var status = await _statuRepository.GetByIdAsync(user.StatusId);
            if (status?.Id == 5) throw new UserBlockedException($"{status?.Description}");

            return (user.Email, user.Username ?? string.Empty);
        }

        public async Task<LoginResponseDto> ExecuteLoginAsync(LoginRequestDto request, ClientInfoDto? client = null)
        {
            var email = new Email(request.Email);
            
            var user = await _userRespository.GetByEmailAsync(email.Value)
                ?? throw new InvalidPasswordException("Credenciales inválidas");

            var role = RoleNames.FromId(user.RoleId);

            var status = await _statuRepository.GetByIdAsync(user.StatusId);

            if (status?.Id == 5) throw new UserBlockedException($"{status?.Description}");
            
            var validPassword = await _passwordHasher.VerifyPasswordAsync(request.Password, user.Password);
            if (!validPassword) throw new InvalidPasswordException("Credenciales inválidas");

            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();
            var refreshDaysRaw = Environment.GetEnvironmentVariable("REFRESH_TOKEN_EXPIRYDAYS");
            var refreshDays = int.TryParse(refreshDaysRaw, out var days) ? days : 7;
            var refreshExpiresAt = DateTime.UtcNow.AddDays(refreshDays);

            var now = DateTime.UtcNow;
            var refreshTokenId = Guid.NewGuid();

            await _refreshTokenRepository.AddAsync(new RefreshToken(
                refreshTokenId,
                user.Id,
                refreshToken,
                refreshExpiresAt,
                DateTime.MinValue,
                now
            ));

            await _userSessionRepository.AddAsync(new UserSession(
                Guid.NewGuid(),
                user.Id,
                refreshTokenId,
                string.IsNullOrWhiteSpace(client?.UserAgent) ? "web" : client.UserAgent,
                client?.IpAddress,
                now,
                now,
                null
            ));

            return new LoginResponseDto
            {
                UserId = user.Id,
                Name = user.Name ?? string.Empty,
                Email = email.Value,
                Role = role,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                RefreshExpiresAt = refreshExpiresAt
            };
        }

        public async Task<string> ExecuteLogoutAsync(Guid userId, Guid tokenId, DateTime expiresAt)
        {
            var revokedAt = DateTime.UtcNow;
            var revokedToken = new RevokedToken(
                Guid.NewGuid(),
                tokenId,
                userId,
                revokedAt,
                expiresAt
            );

            await _revokedTokenRepository.AddAsync(revokedToken);
            await _refreshTokenRepository.RevokeAllByUserIdAsync(userId);
            await _userSessionRepository.RevokeAllByUserIdAsync(userId);

            return "Sesión cerrada correctamente.";
        }

        public async Task<IssuedSessionDto> ExecuteRefreshToken(RefreshTokenRequestDto request, ClientInfoDto? client = null)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                throw new UnauthorizedAccessException("El refresh token es obligatorio.");
            }

            var storedToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken) ?? throw new UnauthorizedAccessException("El refresh token no es válido o ha expirado.");
            var now = DateTime.UtcNow;
            var isRevoked = storedToken.Revoked_at > DateTime.MinValue;
            var isExpired = storedToken.Expires_at <= now;

            if (isRevoked || isExpired)
            {
                throw new UnauthorizedAccessException("El refresh token no es válido o ha expirado.");
            }

            var user = await _userRespository.GetByIdSync(storedToken.User_id)
                ?? throw new UnauthorizedAccessException("Usuario no encontrado.");

            var status = await _statuRepository.GetByIdAsync(user.StatusId);
            if (status is null || !status.Name.Equals("ACTIVE", StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException("La cuenta no está activa.");
            }

            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();
            var refreshDaysRaw = Environment.GetEnvironmentVariable("REFRESH_TOKEN_EXPIRYDAYS");
            var refreshDays = int.TryParse(refreshDaysRaw, out var days) ? days : 7;
            var refreshExpiresAt = now.AddDays(refreshDays);

            var oldSession = await _userSessionRepository.GetByRefreshTokenIdAsync(storedToken.Id);
            if (oldSession is not null)
            {
                oldSession.Revoke();
                await _userSessionRepository.UpdateAsync(oldSession);
            }

            storedToken.Revoked_at = now;
            await _refreshTokenRepository.UpdateAsync(storedToken);

            var newRefreshTokenId = Guid.NewGuid();

            await _refreshTokenRepository.AddAsync(new RefreshToken(
                newRefreshTokenId,
                user.Id,
                refreshToken,
                refreshExpiresAt,
                DateTime.MinValue,
                now
            ));

            await _userSessionRepository.AddAsync(new UserSession(
                Guid.NewGuid(),
                user.Id,
                newRefreshTokenId,
                string.IsNullOrWhiteSpace(client?.UserAgent) ? "web" : client.UserAgent,
                client?.IpAddress,
                now,
                now,
                null
            ));

            return new IssuedSessionDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                RefreshExpiresAt = refreshExpiresAt
            };
        }
    }
}
