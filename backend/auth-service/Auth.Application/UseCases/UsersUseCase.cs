using Auth.Application.Dtos.Users;
using Auth.Application.Mappings;
using Auth.Application.Ports.In;
using Auth.Domain.Exceptions;
using Auth.Domain.Ports.Out;
using Auth.Domain.ValueObjects;

namespace Auth.Application.UseCases
{
    public class UsersUseCase(IUserRespository userRespository, IPasswordHasher passwordHasher) : IUsersUseCase
    {
        private readonly IUserRespository _userRespository = userRespository;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;

        public async Task<string> ExecuteUpdateCredentialsAsync(Guid userId, UpdateCredentialsRequest request)
        {
            var user = await _userRespository.GetByIdSync(userId)
                ?? throw new UserNotFoundException("Usuario no encontrado");

            var hasName = !string.IsNullOrWhiteSpace(request.Name);
            var hasEmail = !string.IsNullOrWhiteSpace(request.Email);
            var hasPassword = !string.IsNullOrWhiteSpace(request.Password);
            var hasTel = !string.IsNullOrWhiteSpace(request.Tel);
            var hasAvatar = !string.IsNullOrWhiteSpace(request.AvatarUrl);

            if (!hasEmail && !hasPassword && !hasName && !hasTel && !hasAvatar)
                throw new InvalidParameterException("Debes enviar al menos un campo para actualizar.");

            if (hasEmail)
            {
                var normalizedEmail = new Email(request.Email!.Trim());
                var userByEmail = await _userRespository.GetByEmailAsync(normalizedEmail.Value);
                if (userByEmail is not null && userByEmail.Id != userId)
                    throw new UserAlreadyExistsException("El email ya está en uso.");

                user.UpdateEmail(normalizedEmail.Value);
            }

            if (hasPassword)
            {
                var passwordHash = _passwordHasher.HashPassword(request.Password!);
                user.UpdatePassword(passwordHash);
            }

            if (hasName)
            {
                user.UpdateDisplayName(request.Name!);
            }
             
            if (hasTel)
            {
                user.UpdateTel(request.Tel!);
            }

            if (hasAvatar)
            {
                user.UpdateAvatarUrl(request.AvatarUrl!);
            }

            await _userRespository.UpdateAsync(user);

            return "Credenciales actualizadas correctamente.";
        }

        public async Task<string> ExecuteDeleteMyAccountAsync(Guid userId)
        {
            var user = await _userRespository.GetByIdSync(userId)
                ?? throw new UserNotFoundException("Usuario no encontrado");

            await _userRespository.DeleteAsync(user);

            return "Cuenta eliminada correctamente.";
        }

        public async Task<UserAllResponse> ExecuteGetUserByIdAsync(Guid userId)
        {
            var user = await _userRespository.GetByIdSync(userId)
                ?? throw new UserNotFoundException("Usuario no encontrado");

            return UserMapping.ToResponse(user);
        }

        public async Task<UsersReponse> ExecuteGetByUsersAsync(int page, int limit)
        {
            if (page < 1) throw new InvalidParameterException("La página debe ser mayor o igual a 1");
            if (limit < 1) throw new InvalidParameterException("El límite debe ser mayor o igual a 1");

            var users = await _userRespository.GetByUsersAsync(page, limit);
            var totalCount = users.Count;

            return new UsersReponse
            {
                TotalCount = totalCount,
                Data = [.. users.Select(user => new UserAllResponse
                {
                    Id = user.Id,
                    Email = user.Email,
                    Name = user.Name ?? string.Empty,
                    Username = user.Username ?? string.Empty,
                    AvatarUrl = user.AvatarUrl ?? string.Empty,
                    Tel = user.Tel ?? string.Empty,
                    Role = user.RoleId,
                    Status = user.StatusId,
                    CreatedAt = user.Created_at,
                    UpdatedAt = user.Updated_at
                })]
            };
        }
    }
}
