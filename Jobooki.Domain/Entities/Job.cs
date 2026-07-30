using Jobooki.Domain.Common;
using Jobooki.Domain.Enums;

namespace Jobooki.Domain.Entities;

public class Job : BaseEntity
{
    public Job()
    {
        
    }
    public Job(string title, string description, decimal salary, DateTime deadline)
    {
        Salary = salary;
        Title = title;
        Description = description;
        Deadline = deadline;
    }

    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Salary { get; set; }
    public DateTime Deadline { get; private set; }
    public EmploymentType EmploymentType { get; set; }
    public JobStatus Status { get; set; }
    public Guid CompanyId { get; set; }

    public Company Company { get; set; }
    public List<JobSkill> JobSkills { get; set; } = new();
    public List<Application> Applications { get; set; } = new();
    public Guid CompanyBranchId { get; set; }
    public CompanyBranch CompanyBranch { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; }

    public JobPackage Package { get; set; }

    public Order? Order { get; set; }
    
    public bool IsFeatured { get; set; }

    public DateTime? FeaturedUntil { get; set; }

    public override void Validate()
    {
        if (Deadline <= DateTime.UtcNow)
            throw new ArgumentException("Deadline must be in the future.");
        if (string.IsNullOrWhiteSpace(Title))
            throw new ArgumentException("Title is required.");

        if (string.IsNullOrWhiteSpace(Description))
            throw new ArgumentException("Description is required.");

        if (Salary < 0)
            throw new ArgumentException("Salary cannot be negative.");

        if (Deadline <= DateTime.UtcNow)
            throw new ArgumentException("Deadline must be in the future.");

        if (CompanyId == Guid.Empty)
            throw new ArgumentException("CompanyId is required.");

        if (CompanyBranchId == Guid.Empty)
            throw new ArgumentException("CompanyBranchId is required.");

        if (CategoryId == Guid.Empty)
            throw new ArgumentException("CategoryId is required.");
    }
}
