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
    public Guid EmployerId { get; set; }
    public User Employer { get; set; }
    public List<JobSkill> JobSkills { get; set; } = new();
    public List<Application> Applications { get; set; } = new();

    public override void Validate()
    {
        if (Deadline <= DateTime.UtcNow)
            throw new ArgumentException("Deadline must be in the future.");
    }
}