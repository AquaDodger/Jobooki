using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class Resume : BaseEntity
{
    public Resume()
    {
        
    }
    public Resume(string title, string summary, Guid userId)
    {
        Title = title;
        Summary = summary;
        UserId = userId;
    }
    public string Title { get; set; }
    public string Summary { get; set; }
    public User User { get; set; }
    public Attachment Attachment { get; set; }
    public List<Application> Applications { get; set; } = new();
    public Guid UserId { get; set; }
    public override void Validate()
    {
        if (string.IsNullOrWhiteSpace(Title))
            throw new ArgumentException("Title is required.");

        if (string.IsNullOrWhiteSpace(Summary))
            throw new ArgumentException("Summary is required.");

        if (UserId == Guid.Empty)
            throw new ArgumentException("UserId is required.");
    }
}