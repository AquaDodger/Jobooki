using Jobooki.Domain.Entities;
using Jobooki.Persistence.Context;
using Jobooki.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Jobooki.Persistence.Repositories;

public class ResumeRepository(JobookiDbContext context)
    : IResumeRepository
{
    public async Task<Resume?> GetByUserIdAsync(Guid userId)
    {
        return await context.Resumes
            .Include(x => x.Attachment)
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                !x.IsDeleted);
    }

    public async Task AddAsync(Resume resume)
    {
        await context.Resumes.AddAsync(resume);
    }

    public Task UpdateAsync(Resume resume)
    {
        context.Resumes.Update(resume);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var resume = await context.Resumes.FindAsync(id);

        if (resume is null)
            return;

        resume.SetAsDeleted();
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}