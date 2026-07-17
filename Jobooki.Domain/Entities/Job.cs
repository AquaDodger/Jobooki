using Jobooki.Domain.Common;
using Jobooki.Domain.Enums;

namespace Jobooki.Domain.Entities;

public class Job : BaseEntity
{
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

    public override void Validate()
    {
        if (Deadline <= DateTime.UtcNow)
            throw new ArgumentException("Deadline must be in the future.");
    }
}
