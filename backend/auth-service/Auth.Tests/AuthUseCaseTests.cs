using Auth.Application.Dtos.Auth;
using Auth.Application.Ports.Out;
using Auth.Application.UseCases;
using Auth.Domain.Entities;
using Auth.Domain.Exceptions;
using Auth.Domain.Ports.Out;

namespace Auth.Tests;

public class AuthUseCaseTests
{
    [Fact]
    public async Task ExecuteCreateAsync_WhenRequestIsValid_CreatesUser()
    {
        var userRepo = new FakeUserRepository();
        var revokedRepo = new FakeRevokedTokenRepository();
        var passwordHasher = new FakePasswordHasher();
        var jwtService = new FakeJwtService();
        var roleRepo = new FakeRoleRepository();
        var statusRepo = new FakeStatusRepository();
        var refreshRepo = new FakeRefreshTokenRepository();
        var sut = new AuthUseCase(userRepo, revokedRepo, passwordHasher, jwtService, roleRepo, statusRepo, refreshRepo, new FakeUserSessionRepository(), new FakeRegistrationDraftRepository(), new FakeUserPreferenceRepository());

        var request = new CreateRequestDto
        {
            Name = "Fran",
            Username = "fran",
            Email = "fran@mail.com",
            Password = "123456",
            Tel = 999999999,
            AvatarUrl = ""
        };

        var result = await sut.ExecuteCreateAsync(request);

        Assert.Equal("Usuario creado correctamente.", result);
        Assert.Single(userRepo.UsersById);
    }

    [Fact]
    public async Task ExecuteCreateAsync_WhenEmailExists_ThrowsUserAlreadyExistsException()
    {
        var userRepo = new FakeUserRepository();
        userRepo.ExistingEmails.Add("fran@mail.com");

        var sut = new AuthUseCase(userRepo, new FakeRevokedTokenRepository(), new FakePasswordHasher(), new FakeJwtService(), new FakeRoleRepository(), new FakeStatusRepository(), new FakeRefreshTokenRepository(), new FakeUserSessionRepository(), new FakeRegistrationDraftRepository(), new FakeUserPreferenceRepository());

        var request = new CreateRequestDto
        {
            Name = "Fran",
            Username = "fran",
            Email = "fran@mail.com",
            Password = "123456",
            Tel = 999999999,
            AvatarUrl = ""
        };

        await Assert.ThrowsAsync<UserAlreadyExistsException>(() => sut.ExecuteCreateAsync(request));
    }

    [Fact]
    public async Task ExecuteLoginAsync_WhenPasswordIsInvalid_ThrowsInvalidPasswordException()
    {
        var user = TestUser();
        var userRepo = new FakeUserRepository();
        userRepo.UsersByEmail[user.Email] = user;

        var sut = new AuthUseCase(userRepo, new FakeRevokedTokenRepository(), new FakePasswordHasher(), new FakeJwtService(), new FakeRoleRepository(), new FakeStatusRepository(), new FakeRefreshTokenRepository(), new FakeUserSessionRepository(), new FakeRegistrationDraftRepository(), new FakeUserPreferenceRepository());

        var request = new LoginRequestDto { Email = user.Email, Password = "bad-password" };

        await Assert.ThrowsAsync<InvalidPasswordException>(() => sut.ExecuteLoginAsync(request));
    }

    [Fact]
    public async Task ExecuteLoginAsync_WhenCredentialsAreValid_ReturnsTokensAndStoresRefresh()
    {
        var user = TestUser();
        var userRepo = new FakeUserRepository();
        userRepo.UsersByEmail[user.Email] = user;
        var refreshRepo = new FakeRefreshTokenRepository();

        var sut = new AuthUseCase(userRepo, new FakeRevokedTokenRepository(), new FakePasswordHasher(), new FakeJwtService(), new FakeRoleRepository(), new FakeStatusRepository(), refreshRepo, new FakeUserSessionRepository(), new FakeRegistrationDraftRepository(), new FakeUserPreferenceRepository());

        var response = await sut.ExecuteLoginAsync(new LoginRequestDto { Email = user.Email, Password = "123456" });

        Assert.False(string.IsNullOrWhiteSpace(response.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(response.RefreshToken));
        Assert.Equal(1, refreshRepo.AddCalls);
    }

    [Fact]
    public async Task ExecuteRefreshToken_WhenRefreshTokenMissing_ThrowsUnauthorizedAccessException()
    {
        var sut = new AuthUseCase(new FakeUserRepository(), new FakeRevokedTokenRepository(), new FakePasswordHasher(), new FakeJwtService(), new FakeRoleRepository(), new FakeStatusRepository(), new FakeRefreshTokenRepository(), new FakeUserSessionRepository(), new FakeRegistrationDraftRepository(), new FakeUserPreferenceRepository());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => sut.ExecuteRefreshToken(new RefreshTokenRequestDto { RefreshToken = "" }));
    }

    [Fact]
    public async Task ExecuteRefreshToken_WhenTokenExpired_ThrowsUnauthorizedAccessException()
    {
        var user = TestUser();
        var userRepo = new FakeUserRepository();
        userRepo.UsersById[user.Id] = user;

        var refreshRepo = new FakeRefreshTokenRepository();
        refreshRepo.Tokens.Add(new RefreshToken(Guid.NewGuid(), user.Id, "old", DateTime.UtcNow.AddMinutes(-1), DateTime.MinValue, DateTime.UtcNow.AddDays(-1)));

        var sut = new AuthUseCase(userRepo, new FakeRevokedTokenRepository(), new FakePasswordHasher(), new FakeJwtService(), new FakeRoleRepository(), new FakeStatusRepository(), refreshRepo, new FakeUserSessionRepository(), new FakeRegistrationDraftRepository(), new FakeUserPreferenceRepository());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => sut.ExecuteRefreshToken(new RefreshTokenRequestDto { RefreshToken = "old" }));
    }

    [Fact]
    public async Task ExecuteRefreshToken_WhenTokenIsValid_RotatesRefreshToken()
    {
        var user = TestUser();
        var userRepo = new FakeUserRepository();
        userRepo.UsersById[user.Id] = user;

        var refreshRepo = new FakeRefreshTokenRepository();
        var oldToken = new RefreshToken(Guid.NewGuid(), user.Id, "old", DateTime.UtcNow.AddDays(1), DateTime.MinValue, DateTime.UtcNow);
        refreshRepo.Tokens.Add(oldToken);

        var sut = new AuthUseCase(userRepo, new FakeRevokedTokenRepository(), new FakePasswordHasher(), new FakeJwtService(), new FakeRoleRepository(), new FakeStatusRepository(), refreshRepo, new FakeUserSessionRepository(), new FakeRegistrationDraftRepository(), new FakeUserPreferenceRepository());

        var session = await sut.ExecuteRefreshToken(new RefreshTokenRequestDto { RefreshToken = "old" });

        Assert.False(string.IsNullOrWhiteSpace(session.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(session.RefreshToken));
        Assert.True(oldToken.Revoked_at > DateTime.MinValue);
        Assert.True(refreshRepo.UpdateCalls >= 1);
        Assert.True(refreshRepo.AddCalls >= 1);
    }

    [Fact]
    public async Task ExecuteLogoutAsync_StoresRevokedToken()
    {
        var revokedRepo = new FakeRevokedTokenRepository();
        var sut = new AuthUseCase(new FakeUserRepository(), revokedRepo, new FakePasswordHasher(), new FakeJwtService(), new FakeRoleRepository(), new FakeStatusRepository(), new FakeRefreshTokenRepository(), new FakeUserSessionRepository(), new FakeRegistrationDraftRepository(), new FakeUserPreferenceRepository());

        var response = await sut.ExecuteLogoutAsync(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.AddMinutes(30));

        Assert.Equal("Sesión cerrada correctamente.", response);
        Assert.Single(revokedRepo.Tokens);
    }

    [Fact]
    public async Task ExecuteRegisterStep1Async_WhenRequestIsValid_CreatesDraft()
    {
        var userRepo = new FakeUserRepository();
        var draftRepo = new FakeRegistrationDraftRepository();
        var sut = new AuthUseCase(userRepo, new FakeRevokedTokenRepository(), new FakePasswordHasher(), new FakeJwtService(), new FakeRoleRepository(), new FakeStatusRepository(), new FakeRefreshTokenRepository(), new FakeUserSessionRepository(), draftRepo, new FakeUserPreferenceRepository());

        var result = await sut.ExecuteRegisterStep1Async(new RegisterStep1RequestDto
        {
            Email = "flow@mail.com",
            Password = "123456789012"
        });

        Assert.Equal(1, result.CurrentStep);
        Assert.True(draftRepo.Drafts.ContainsKey(result.RegistrationId));
    }

    [Fact]
    public async Task ExecuteRegisterStep3Async_WhenFlowIsCompleted_CreatesUserAndPreference()
    {
        var userRepo = new FakeUserRepository();
        var draftRepo = new FakeRegistrationDraftRepository();
        var preferenceRepo = new FakeUserPreferenceRepository();
        var sut = new AuthUseCase(userRepo, new FakeRevokedTokenRepository(), new FakePasswordHasher(), new FakeJwtService(), new FakeRoleRepository(), new FakeStatusRepository(), new FakeRefreshTokenRepository(), new FakeUserSessionRepository(), draftRepo, preferenceRepo);

        var step1 = await sut.ExecuteRegisterStep1Async(new RegisterStep1RequestDto
        {
            Email = "flow2@mail.com",
            Password = "123456789012"
        });

        await sut.ExecuteRegisterStep2Async(new RegisterStep2RequestDto
        {
            RegistrationId = step1.RegistrationId,
            Name = "Fran",
            Username = "fran",
            Tel = 999999999,
            AvatarUrl = ""
        });

        var result = await sut.ExecuteRegisterStep3Async(new RegisterStep3RequestDto
        {
            RegistrationId = step1.RegistrationId,
            Theme = "dark",
            Accent = "blue",
            Ajuste = "compact"
        });

        Assert.Equal("Registro completado correctamente.", result);
        Assert.Single(userRepo.UsersById);
        Assert.Single(preferenceRepo.Preferences);
        Assert.Empty(draftRepo.Drafts);
    }

    private static User TestUser()
    {
        return new User(
            Guid.NewGuid(),
            "Fran",
            "fran",
            "fran@mail.com",
            "hash:123456",
            true,
            "",
            true,
            "999999999",
            2,
            1,
            DateTime.UtcNow,
            DateTime.UtcNow);
    }
private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string HashPassword(string password) => $"hash:{password}";
        public Task<bool> VerifyPasswordAsync(string password, string hashedPassword) => Task.FromResult(hashedPassword == $"hash:{password}");
    }

    private sealed class FakeJwtService : IJwtService
    {
        public string GenerateAccessToken(User user, Guid? sessionId = null) => $"access-{user.Id}";
        public string GenerateRefreshToken() => $"refresh-{Guid.NewGuid()}";
        public string GenerateToken(User user) => GenerateAccessToken(user);
    }

    private sealed class FakeRoleRepository : IRoleRepository
    {
        public Task AddRole(Role role) => Task.CompletedTask;
        public Task<bool> ExistByIdAsync(int roleId) => Task.FromResult(true);
        public Task<IEnumerable<Role>> GetAllAsync() => Task.FromResult<IEnumerable<Role>>([]);
        public Task<Role?> GetByIdAsync(int roleId) => Task.FromResult<Role?>(new Role(roleId, "USER", "", DateTime.UtcNow));
    }

    private sealed class FakeStatusRepository : IStatuRepository
    {
        public Task AddStatus(Status status) => Task.CompletedTask;
        public Task<bool> ExistByIdAsync(int statusId) => Task.FromResult(true);
        public Task<IEnumerable<Status>> GetAllAsync() => Task.FromResult<IEnumerable<Status>>([]);
        public Task<Status?> GetByIdAsync(int statusId)
        {
            var name = statusId == 5 ? "BLOCKED" : "ACTIVE";
            return Task.FromResult<Status?>(new Status(statusId, name, name, DateTime.UtcNow));
        }
    }

    private sealed class FakeUserSessionRepository : IUserSessionRepository
    {
        public readonly List<UserSession> Sessions = [];

        public Task AddAsync(UserSession session)
        {
            Sessions.Add(session);
            return Task.CompletedTask;
        }

        public Task<UserSession?> GetByRefreshTokenIdAsync(Guid refreshTokenId)
        {
            return Task.FromResult(Sessions.FirstOrDefault(s => s.Refresh_token_id == refreshTokenId && s.Revoked_at == null));
        }

        public Task RevokeAllByUserIdAsync(Guid userId)
        {
            foreach (var s in Sessions.Where(s => s.User_id == userId && s.Revoked_at == null))
            {
                s.Revoke();
            }

            return Task.CompletedTask;
        }

        public Task UpdateAsync(UserSession session)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class FakeUserRepository : IUserRespository
    {
        public Dictionary<Guid, User> UsersById { get; } = [];
        public Dictionary<string, User> UsersByEmail { get; } = new(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> ExistingEmails { get; } = new(StringComparer.OrdinalIgnoreCase);

        public Task AddAsync(User user)
        {
            UsersById[user.Id] = user;
            UsersByEmail[user.Email] = user;
            ExistingEmails.Add(user.Email);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(User user)
        {
            UsersById.Remove(user.Id);
            UsersByEmail.Remove(user.Email);
            ExistingEmails.Remove(user.Email);
            return Task.CompletedTask;
        }

        public Task<bool> ExistByEmailUserAsync(string email) => Task.FromResult(ExistingEmails.Contains(email) || UsersByEmail.ContainsKey(email));
        public Task<bool> ExitsByIdSync(Guid id) => Task.FromResult(UsersById.ContainsKey(id));
        public Task<User?> GetByEmailAsync(string email) => Task.FromResult(UsersByEmail.TryGetValue(email, out var u) ? u : null);
        public Task<User?> GetByIdSync(Guid id) => Task.FromResult(UsersById.TryGetValue(id, out var u) ? u : null);
        public Task<List<User>> GetByUsersAsync(int page, int limit) => Task.FromResult(UsersById.Values.ToList());
        public Task<int> GetTotalUsersAsync() => Task.FromResult(UsersById.Count);
        public Task UpdateAsync(User user)
        {
            UsersById[user.Id] = user;
            UsersByEmail[user.Email] = user;
            ExistingEmails.Add(user.Email);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeRevokedTokenRepository : IRevokedTokenRepository
    {
        public List<RevokedToken> Tokens { get; } = [];
        public Task AddAsync(RevokedToken revokedToken)
        {
            Tokens.Add(revokedToken);
            return Task.CompletedTask;
        }
        public Task DeleteAsync(Guid id)
        {
            Tokens.RemoveAll(t => t.Id == id);
            return Task.CompletedTask;
        }
        public Task<RevokedToken?> GetByIdAsync(Guid id) => Task.FromResult(Tokens.FirstOrDefault(t => t.Jti == id));
        public Task<List<RevokedToken>> GetByUserIdAsync(Guid userId) => Task.FromResult(Tokens.Where(t => t.UserId == userId).ToList());
    }

    private sealed class FakeRefreshTokenRepository : IRefreshTokenRepository
    {
        public List<RefreshToken> Tokens { get; } = [];
        public int AddCalls { get; private set; }
        public int UpdateCalls { get; private set; }

        public Task AddAsync(RefreshToken refreshToken)
        {
            AddCalls++;
            Tokens.Add(refreshToken);
            return Task.CompletedTask;
        }

        public Task<RefreshToken?> GetByTokenAsync(string token)
        {
            return Task.FromResult(Tokens.FirstOrDefault(x => x.Token_hash == token));
        }

        public Task RevokeAllByUserIdAsync(Guid userId)
        {
            foreach (var token in Tokens.Where(t => t.User_id == userId))
            {
                token.Revoked_at = DateTime.UtcNow;
            }
            return Task.CompletedTask;
        }

        public Task UpdateAsync(RefreshToken refreshToken)
        {
            UpdateCalls++;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeRegistrationDraftRepository : IRegistrationDraftRepository
    {
        public Dictionary<Guid, RegistrationDraft> Drafts { get; } = [];

        public Task AddAsync(RegistrationDraft draft)
        {
            Drafts[draft.Id] = draft;
            return Task.CompletedTask;
        }

        public Task<RegistrationDraft?> GetByIdAsync(Guid id)
        {
            return Task.FromResult(Drafts.TryGetValue(id, out var draft) ? draft : null);
        }

        public Task UpdateAsync(RegistrationDraft draft)
        {
            Drafts[draft.Id] = draft;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(RegistrationDraft draft)
        {
            Drafts.Remove(draft.Id);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeUserPreferenceRepository : IUserPreferenceRepository
    {
        public List<UserPreference> Preferences { get; } = [];

        public Task AddAsync(UserPreference preference)
        {
            Preferences.Add(preference);
            return Task.CompletedTask;
        }
    }
}
