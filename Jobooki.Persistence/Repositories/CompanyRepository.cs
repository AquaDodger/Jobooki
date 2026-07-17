using Jobooki.Domain.Entities;
using Jobooki.Persistence.Context;
using Jobooki.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Jobooki.Persistence.Repositories;

public class CompanyRepository : ICompanyRepository
{
    private readonly JobookiDbContext _context;

    public CompanyRepository(JobookiDbContext context)
    {
        _context = context;
    }

    public async Task<List<Company>> GetAllAsync()
    {
        return await _context.Companies
            .Where(x => !x.IsDeleted)
            .ToListAsync();
    }

    public async Task<Company?> GetByIdAsync(Guid id)
    {
        return await _context.Companies
            .Include(x => x.Branches)
            .Include(x => x.Employers)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    public async Task<Company?> GetByEmployerIdAsync(Guid employerId)
    {
        return await _context.Companies
            .Include(x => x.Employers)
            .FirstOrDefaultAsync(x =>
                x.Employers.Any(e => e.Id == employerId)
                && !x.IsDeleted);
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Companies
            .AnyAsync(x => x.Id == id && !x.IsDeleted);
    }

    public async Task AddAsync(Company company)
    {
        await _context.Companies.AddAsync(company);
    }

    public Task UpdateAsync(Company company)
    {
        company.ModifiedAt = DateTime.UtcNow;
        _context.Companies.Update(company);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var company = await GetByIdAsync(id);
        if (company is null)
            return;

        company.SetAsDeleted();
        _context.Companies.Update(company);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}