using System;
using TaskManager.Domain.Security;

namespace TaskManager.Domain.Entities;

public class User
{
    public Guid Id { get; }
    public string Email { get; }
    public string PasswordHash { get; }

    private User(Guid id, string email, string passwordHash)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
    }

    public static User Create(string email, string password, IPasswordHasher hasher)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email cannot be empty");
        if (password == null || password.Length < 8) throw new ArgumentException("Password too short");
        var hash = hasher.Hash(password);
        return new User(Guid.NewGuid(), email, hash);
    }
}
