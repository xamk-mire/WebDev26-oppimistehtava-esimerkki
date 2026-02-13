using Moisture.Backend.Api.Models.Entities;

namespace Moisture.Backend.Api.Repositories;

public interface IAuthRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User> AddAsync(User user, CancellationToken cancellationToken = default);
}

