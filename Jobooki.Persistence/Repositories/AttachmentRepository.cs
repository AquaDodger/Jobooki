using Jobooki.Domain.Entities;
using Jobooki.Persistence.Context;
using Jobooki.Persistence.Interfaces;

namespace Jobooki.Persistence.Repositories;

public class AttachmentRepository : IAttachmentRepository
{
    private readonly JobookiDbContext _context;

    public AttachmentRepository(JobookiDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Attachment attachment)
    {
        await _context.Attachments.AddAsync(attachment);
    }

    public Task UpdateAsync(Attachment attachment)
    {
        _context.Attachments.Update(attachment);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var attachment = await _context.Attachments.FindAsync(id);
        if (attachment == null)
            return;
        
        attachment.SetAsDeleted();
        _context.Attachments.Update(attachment);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}