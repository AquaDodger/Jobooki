using Jobooki.Domain.Entities;
using Jobooki.Persistence.Context;
using Jobooki.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Jobooki.Persistence.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly JobookiDbContext _context;

    public RefreshTokenRepository(JobookiDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(RefreshToken token)
    {
        await _context.RefreshTokens.AddAsync(token);
    }

    public async Task<RefreshToken?> GetByTokenAsync(string token)
    {
        return await _context.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x =>
                x.Token == token &&
                !x.IsRevoked);
    }
    

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}