using Jobooki.Domain.Enums;

namespace Jobooki.Application.DTOs.Job;

public record UpdateJobDto(
    Guid Id,
    string Title,
    string Description,
    decimal Salary,
    DateTime Deadline,
    EmploymentType EmploymentType,
    Guid CategoryId,
    Guid CompanyBranchId
);