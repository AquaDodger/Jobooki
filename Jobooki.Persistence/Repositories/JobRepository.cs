using Jobooki.Domain.Entities;
using Jobooki.Persistence.Context;
using Jobooki.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Jobooki.Persistence.Repositories;

public class JobRepository : IJobRepository
{
    private readonly JobookiDbContext _context;

    public JobRepository(JobookiDbContext context)
    {
        _context = context;
    }

    public async Task<List<Job>> GetEmployerJobsAsync(Guid companyId)
    {
        return await _context.Jobs
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .Include(x => x.Category)
            .Include(x => x.CompanyBranch)
            .ToListAsync();
    }

    public async Task<Job?> GetByIdAsync(Guid id)
    {
        return await _context.Jobs
            .Include(x => x.Category)
            .Include(x => x.CompanyBranch)
            .Include(x => x.Applications)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    public async Task AddAsync(Job job)
    {
        await _context.Jobs.AddAsync(job);
    }

    public Task UpdateAsync(Job job)
    {
        job.ModifiedAt = DateTime.UtcNow;
        _context.Jobs.Update(job);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var job = await GetByIdAsync(id);
        if (job is null)
            return;
        job.SetAsDeleted();
        _context.Jobs.Update(job);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}