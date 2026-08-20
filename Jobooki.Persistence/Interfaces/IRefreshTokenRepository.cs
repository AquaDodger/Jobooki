using Jobooki.Domain.Entities;

namespace Jobooki.Persistence.Interfaces;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken refreshToken);

    Task<RefreshToken?> GetByTokenAsync(string token);

    Task SaveChangesAsync();
}