using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class Notification : BaseEntity
{
    public Notification(string title, string message, bool isRead, Guid userId)
    {
        Title = title;
        Message = message;
        IsRead = isRead;
        UserId = userId;
    }
    public Guid UserId { get; set; }
    public string Title { get; set; }
    public string Message { get; set; }
    public bool IsRead { get; set; }
    public User User { get; set; }
    public override void Validate()
    {
        
    }
}