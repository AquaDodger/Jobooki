using Jobooki.Domain.Entities;

namespace Jobooki.Application.Interfaces;

public interface IJwtService
{
    public Task<string> GenerateTokenAsync(User user);
}