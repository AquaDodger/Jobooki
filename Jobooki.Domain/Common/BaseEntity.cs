using Jobooki.Domain.Interfaces;

namespace Jobooki.Domain.Common;

public abstract class BaseEntity : IAuditableEntity, ISoftDelete
{
    public Guid Id { get; private set; } = new SequentialGuid.SequentialGuid();

    public abstract void Validate();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    public void SetAsDeleted()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

   
}