using Jobooki.Domain.Enums;

namespace Jobooki.Persistence.DTOs.Job;

public record UpdateJobDto(
    Guid Id,
    string Title,
    string Description,
    decimal Salary,
    DateTime Deadline,
    EmploymentType EmploymentType,
    Guid CategoryId,
    Guid? CompanyBranchId
);