using Jobooki.Domain.Enums;

namespace Jobooki.Persistence.DTOs.Job;

public record JobListDto(
    Guid Id,
    string Title,
    decimal Salary,
    EmploymentType EmploymentType,
    string CompanyName,
    string? City,
    DateTime Deadline
);