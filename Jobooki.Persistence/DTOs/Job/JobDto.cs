using Jobooki.Domain.Enums;

namespace Jobooki.Persistence.DTOs.Job;

public record JobDto(
    Guid Id,
    string Title,
    string Description,
    decimal Salary,
    DateTime Deadline,
    EmploymentType EmploymentType,
    JobStatus Status
);