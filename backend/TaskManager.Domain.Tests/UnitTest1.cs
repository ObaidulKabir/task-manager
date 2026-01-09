using System;
using TaskManager.Domain.Security;
using TaskManager.Domain.Entities;
using Xunit;

namespace TaskManager.Domain.Tests;

public class UserTests
{
    private class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => "hashed:" + password;
    }

    [Fact]
    public void CreateUser_EmailCannotBeEmpty()
    {
        var hasher = new FakePasswordHasher();
        Assert.Throws<ArgumentException>(() => User.Create("", "validpass123", hasher));
    }

    [Fact]
    public void CreateUser_PasswordMustMeetMinimumLength()
    {
        var hasher = new FakePasswordHasher();
        Assert.Throws<ArgumentException>(() => User.Create("user@example.com", "short", hasher));
    }

    [Fact]
    public void CreateUser_PasswordMustBeHashed()
    {
        var hasher = new FakePasswordHasher();
        var user = User.Create("user@example.com", "password123", hasher);
        Assert.NotEqual("password123", user.PasswordHash);
        Assert.StartsWith("hashed:", user.PasswordHash);
    }

    [Fact]
    public void CreateUser_MustHaveId()
    {
        var hasher = new FakePasswordHasher();
        var user = User.Create("user@example.com", "password123", hasher);
        Assert.NotEqual(Guid.Empty, user.Id);
    }
}
