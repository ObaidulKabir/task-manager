using System;
using System.Threading.Tasks;
using TaskManager.Domain.Security;
using TaskManager.Application.Registration;
using TaskManager.Application.Abstractions;
using TaskManager.Domain.Entities;
using Xunit;

namespace TaskManager.Application.Tests;

public class RegisterUserTests
{
    private class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => "hash:" + password;
    }

    private class FakeUserRepository : IUserRepository
    {
        public User? Saved { get; private set; }
        public Task<Guid> AddAsync(User user)
        {
            Saved = user;
            return Task.FromResult(user.Id);
        }
    }

    [Fact]
    public async Task Handler_SavesUserAndReturnsId()
    {
        var repo = new FakeUserRepository();
        var hasher = new FakePasswordHasher();
        var handler = new RegisterUserHandler(repo, hasher);
        var cmd = new RegisterUserCommand("user@example.com", "password123");
        var id = await handler.Handle(cmd);
        Assert.NotEqual(Guid.Empty, id);
        Assert.NotNull(repo.Saved);
        Assert.StartsWith("hash:", repo.Saved!.PasswordHash);
    }
}
