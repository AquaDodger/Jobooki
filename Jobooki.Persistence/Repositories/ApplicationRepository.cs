using Jobooki.Persistence.Context;
using Jobooki.Persistence.DTOs.Application;
using Jobooki.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Jobooki.Persistence.Repositories;

public class ApplicationRepository(JobookiDbContext context) : IApplicationRepository
{
    public async Task<List<Domain.Entities.Application>> GetEmployerApplicationsAsync(Guid employerId)
    {
        return await context.Applications
            .Include(x => x.User)
            .Include(x => x.Job)
            .Include(x => x.Resume)
            .Where(x => x.Job.CompanyId == employerId && !x.IsDeleted)
            .ToListAsync();
    }

    public async Task<List<Domain.Entities.Application>> GetUserApplicationsAsync(Guid userId)
    {
        return await context.Applications
            .Include(x => x.Job)
            .Include(x => x.Resume)
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .ToListAsync();
    }

    public async Task<Domain.Entities.Application?> GetByIdAsync(Guid id)
    {
        return await context.Applications
            .Include(x => x.User)
            .Include(x => x.Job)
            .Include(x => x.Resume)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    public async Task<bool> ExistsAsync(Guid userId, Guid jobId)
    {
        return await context.Applications.AnyAsync(x =>
            x.UserId == userId &&
            x.JobId == jobId &&
            !x.IsDeleted);
    }

    public async Task AddAsync(Domain.Entities.Application application)
    {
        await context.Applications.AddAsync(application);
    }

    public Task UpdateAsync(Domain.Entities.Application application)
    {
        application.ModifiedAt = DateTime.UtcNow;
        context.Applications.Update(application);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync( Guid applicationId)
    {
        var application = await GetByIdAsync(applicationId);
        if (application is null)
            return;

        application.SetAsDeleted();
        context.Applications.Update(application);
    }
    

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
    
    public async Task<Domain.Entities.Application?> GetUserApplicationByIdAsync(
        Guid applicationId,
        Guid userId)
    {
        return await context.Applications
            .Include(x => x.Job)
            .Include(x => x.Resume)
            .FirstOrDefaultAsync(x =>
                x.Id == applicationId &&
                x.UserId == userId &&
                !x.IsDeleted);
    }

    public async Task<Domain.Entities.Application?> GetApplicationByJobIdAndUserIdAsync(
        Guid jobId,
        Guid userId)
    {
        return await context.Applications
            .Include(x => x.Job)
            .Include(x => x.Resume)
            .FirstOrDefaultAsync(x =>
                x.JobId == jobId &&
                x.UserId == userId &&
                !x.IsDeleted);
    }
}

    