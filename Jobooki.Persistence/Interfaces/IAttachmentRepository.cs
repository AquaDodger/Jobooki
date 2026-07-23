using Jobooki.Domain.Entities;

namespace Jobooki.Persistence.Interfaces;

public interface IAttachmentRepository
{
    Task AddAsync(Attachment attachment);

    Task UpdateAsync(Attachment attachment);

    Task DeleteAsync(Guid id);

    Task SaveChangesAsync();
}