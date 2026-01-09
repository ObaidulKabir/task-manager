using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using TaskManager.Application.Abstractions;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Persistence;

public class InMemoryUserRepository : IUserRepository
{
    private static readonly ConcurrentDictionary<Guid, User> Store = new();

    public Task<Guid> AddAsync(User user)
    {
        Store[user.Id] = user;
        return Task.FromResult(user.Id);
    }
}
