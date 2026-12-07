using Auth.Application.Ports.In;
using Auth.Domain.Exceptions;
using Auth.Domain.Ports.Out;
using Auth.Domain.Entities;
using Auth.Application.Dtos.Admin;
using Auth.Application.Dtos.Auth;
using Auth.Application.Dtos.Users;
using Auth.Domain.ValueObjects;
using Auth.Application.Mappings;

namespace Auth.Application.UseCases
{
    public class AdminUseCase (IUserRespository userRespository, IPasswordHasher passwordHasher, IRoleRepository roleRepository, IStatuRepository statusRepository) : IAdminUseCase
    {
        private readonly IUserRespository _userRespository = userRespository;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;
        private readonly IRoleRepository _roleRepository = roleRepository;
        private readonly IStatuRepository _statusRepository = statusRepository;

        public async Task<UserAllResponse> ExecuteUpdateUserAsync(Guid userId, AdminUpdateUserRequestDto request)
        {
            var user = await _userRespository.GetByIdSync(userId)
                ?? throw new UserNotFoundException("Usuario no encontrado.");

            var name = request.Name.Trim();
            var email = new Email(request.Email.Trim());
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email.Value))
                throw new InvalidParameterException("El nombre y el correo son obligatorios.");


            var existing = await _userRespository.GetByEmailAsync(email.Value);
            if (existing is not null && existing.Id != userId)
                throw new UserAlreadyExistsException("El email ya está en uso.");

            user.UpdateDisplayName(name);
            user.UpdateEmail(email.Value);
            user.UpdateTel(request.Tel?.Trim() ?? "");
            user.UpdateAvatarUrl(request.AvatarUrl?.Trim() ?? "");

            await _userRespository.UpdateAsync(user);
            return UserMapping.ToResponse(user);
        }

        public async Task<UserAllResponse> ExecuteCreateUserAsync(CreateRequestDto request)
        {
            var name = request.Name.Trim();
            var email = new Email(request.Email.Trim());

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email.Value))
                throw new InvalidParameterException("El nombre y el correo son obligatorios.");
            if (await _userRespository.GetByEmailAsync(email.Value) is not null)
                throw new UserAlreadyExistsException("El email ya está en uso.");

            var now = DateTime.UtcNow;
            var password = _passwordHasher.HashPassword(request.Password);
            var role = await _roleRepository.GetByIdAsync(2)
                ?? throw new InvalidParameterException("Rol inválido.");
            var status = await _statusRepository.GetByIdAsync(1)
                ?? throw new InvalidParameterException("Estado inválido.");

            var user = new User(Guid.NewGuid(), name, email.Value.Take(2).ToString(), email.Value, password, false,
                 request.AvatarUrl?.Trim() ?? "", false, request.Tel.ToString(),
                role.Id, status.Id, now, now);

            await _userRespository.AddAsync(user);
            return UserMapping.ToResponse(user);
        }

        public async Task ExecuteDeleteUserAsync(Guid userId)
        {
            var user = await _userRespository.GetByIdSync(userId)
                ?? throw new UserNotFoundException("Usuario no encontrado.");
            await _userRespository.DeleteAsync(user);
        }

        public async Task<string> ExecuteChangeRolAsync(Guid userId, ChangeRolRequestDto request)
        {
            var user = await _userRespository.GetByIdSync(userId) ?? 
                throw new UserNotFoundException("Usuario no encontrado.");

            user.UpdateRol(request.Role);
            await _userRespository.UpdateAsync(user);
            return "Rol actualizado.";
        }

        public async Task<string> ExecuteChangeStatusAsync(Guid userId, ChangeStatusRequestDto request)
        {
            var user = await _userRespository.GetByIdSync(userId) ??
                throw new UserNotFoundException("Usuario no encontrado.");

            user.UpdateStatus(request.Status);
            await _userRespository.UpdateAsync(user);
            return "Estado actualizado.";
        }

        public async Task<int> ExecuteGetTotalUser()
        {
            var totalUsers = await _userRespository.GetTotalUsersAsync();
            if (totalUsers == 0) return 0;
            return totalUsers;
        }
    }
}
