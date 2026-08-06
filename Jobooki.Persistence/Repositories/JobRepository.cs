using Jobooki.Domain.Entities;
using Jobooki.Domain.Enums;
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
            .Include(x => x.Company)
            .ThenInclude(x => x.Employers)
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
    
    public async Task<List<Job>> GetAllActiveJobsAsync()
    {
        return await _context.Jobs
            .Include(x => x.Category)
            .Include(x => x.Company)
            .Include(x => x.CompanyBranch)
            .ThenInclude(x => x!.City)
            .Where(x => x.Status == JobStatus.Active)
            .OrderByDescending(x =>
                x.IsFeatured &&
                x.FeaturedUntil != null &&
                x.FeaturedUntil > DateTime.UtcNow)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<List<Job>> SearchAsync(string? title, EmploymentType? employmentType,
        Guid? categoryId, decimal? minSalary, decimal? maxSalary, int page, int pageSize)
    {
        IQueryable<Job> query = _context.Jobs
            .Include(x => x.Category)
            .Include(x => x.Company)
            .Include(x => x.CompanyBranch)
            .ThenInclude(x => x!.City)
            .Where(x =>
                !x.IsDeleted &&
                x.Status == JobStatus.Active);

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(x => x.Title.Contains(title));

        if (employmentType.HasValue)
            query = query.Where(x => x.EmploymentType == employmentType);

        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId);

        if (minSalary.HasValue)
            query = query.Where(x => x.Salary >= minSalary);

        if (maxSalary.HasValue)
            query = query.Where(x => x.Salary <= maxSalary);
        
        query = query
            .OrderByDescending(x => x.IsFeatured && x.FeaturedUntil != null && x.FeaturedUntil > DateTime.UtcNow)
            .ThenByDescending(x => x.CreatedAt);
        return await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
    public IQueryable<Job> Search()
    {
        return _context.Jobs
            .Where(x => x.Status == JobStatus.Active)
            .OrderByDescending(x => x.IsFeatured && x.FeaturedUntil != null && x.FeaturedUntil > DateTime.UtcNow)
            .ThenByDescending(x => x.CreatedAt)
            .Include(x => x.Company)
            .Include(x => x.CompanyBranch)
            .ThenInclude(x => x!.City)
            .Include(x => x.Category);
    }
    
    public async Task<List<Job>> GetAllIncludingDeletedAsync()
    {
        return await _context.Jobs
            .IgnoreQueryFilters()
            .Include(x => x.Company)
            .Include(x => x.CompanyBranch)
            .ThenInclude(x => x!.City)
            .Include(x => x.Category)
            .ToListAsync();
    }

    public async Task<Job?> GetByIdIncludingDeletedAsync(Guid id)
    {
        return await _context.Jobs
            .IgnoreQueryFilters()
            .Include(x => x.Company)
            .Include(x => x.CompanyBranch)
            .ThenInclude(x => x!.City)
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}