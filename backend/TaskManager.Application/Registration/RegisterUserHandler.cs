using System;
using System.Threading.Tasks;
using TaskManager.Application.Abstractions;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Security;

namespace TaskManager.Application.Registration;

public class RegisterUserHandler
{
    private readonly IUserRepository _repo;
    private readonly IPasswordHasher _hasher;

    public RegisterUserHandler(IUserRepository repo, IPasswordHasher hasher)
    {
        _repo = repo;
        _hasher = hasher;
    }

    public Task<Guid> Handle(RegisterUserCommand command)
    {
        var user = User.Create(command.Email, command.Password, _hasher);
        return _repo.AddAsync(user);
    }
}
