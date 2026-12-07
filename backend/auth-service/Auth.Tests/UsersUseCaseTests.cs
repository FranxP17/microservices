using Auth.Application.Dtos.Users;
using Auth.Application.UseCases;
using Auth.Domain.Entities;
using Auth.Domain.Exceptions;
using Auth.Domain.Ports.Out;

namespace Auth.Tests;

public class UsersUseCaseTests
{
    [Fact]
    public async Task ExecuteUpdateCredentialsAsync_WhenNoFields_ThrowsInvalidParameterException()
    {
        var userRepo = new FakeUserRepository();
        var user = TestUser();
        userRepo.UsersById[user.Id] = user;

        var sut = new UsersUseCase(userRepo, new FakePasswordHasher());

        var request = new UpdateCredentialsRequestDto();

        await Assert.ThrowsAsync<InvalidParameterException>(() => sut.ExecuteUpdateCredentialsAsync(user.Id, request));
    }

    [Fact]
    public async Task ExecuteUpdateCredentialsAsync_WhenEmailInUse_ThrowsUserAlreadyExistsException()
    {
        var userRepo = new FakeUserRepository();
        var user = TestUser();
        var other = new User(Guid.NewGuid(), "Other", "other", "other@mail.com", "hash:123", true, "", true, "111", 2, 1, DateTime.UtcNow, DateTime.UtcNow);
        userRepo.UsersById[user.Id] = user;
        userRepo.UsersByEmail[other.Email] = other;

        var sut = new UsersUseCase(userRepo, new FakePasswordHasher());

        await Assert.ThrowsAsync<UserAlreadyExistsException>(() => sut.ExecuteUpdateCredentialsAsync(user.Id, new UpdateCredentialsRequestDto { Email = other.Email }));
    }

    [Fact]
    public async Task ExecuteDeleteMyAccountAsync_WhenUserNotFound_ThrowsUserNotFoundException()
    {
        var sut = new UsersUseCase(new FakeUserRepository(), new FakePasswordHasher());

        await Assert.ThrowsAsync<UserNotFoundException>(() => sut.ExecuteDeleteMyAccountAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task ExecuteGetByUsersAsync_WhenPageInvalid_ThrowsInvalidParameterException()
    {
        var sut = new UsersUseCase(new FakeUserRepository(), new FakePasswordHasher());

        await Assert.ThrowsAsync<InvalidParameterException>(() => sut.ExecuteGetByUsersAsync(0, 10));
    }

    [Fact]
    public async Task ExecuteGetByUsersAsync_WhenValid_ReturnsMappedUsers()
    {
        var userRepo = new FakeUserRepository();
        var user = TestUser();
        userRepo.UsersById[user.Id] = user;

        var sut = new UsersUseCase(userRepo, new FakePasswordHasher());

        var result = await sut.ExecuteGetByUsersAsync(1, 10);

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Data);
        Assert.Equal(user.Email, result.Data[0].Email);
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

    private sealed class FakeUserRepository : IUserRespository
    {
        public Dictionary<Guid, User> UsersById { get; } = [];
        public Dictionary<string, User> UsersByEmail { get; } = new(StringComparer.OrdinalIgnoreCase);

        public Task AddAsync(User user)
        {
            UsersById[user.Id] = user;
            UsersByEmail[user.Email] = user;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(User user)
        {
            UsersById.Remove(user.Id);
            UsersByEmail.Remove(user.Email);
            return Task.CompletedTask;
        }

        public Task<bool> ExistByEmailUserAsync(string email) => Task.FromResult(UsersByEmail.ContainsKey(email));
        public Task<bool> ExitsByIdSync(Guid id) => Task.FromResult(UsersById.ContainsKey(id));
        public Task<User?> GetByEmailAsync(string email) => Task.FromResult(UsersByEmail.TryGetValue(email, out var u) ? u : null);
        public Task<User?> GetByIdSync(Guid id) => Task.FromResult(UsersById.TryGetValue(id, out var u) ? u : null);
        public Task<List<User>> GetByUsersAsync(int page, int limit) => Task.FromResult(UsersById.Values.Skip((page - 1) * limit).Take(limit).ToList());
        public Task<int> GetTotalUsersAsync() => Task.FromResult(UsersById.Count);
        public Task UpdateAsync(User user)
        {
            UsersById[user.Id] = user;
            UsersByEmail[user.Email] = user;
            return Task.CompletedTask;
        }
    }
}
