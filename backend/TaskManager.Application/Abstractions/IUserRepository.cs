using System;
using System.Threading.Tasks;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Abstractions;

public interface IUserRepository
{
    Task<Guid> AddAsync(User user);
}
