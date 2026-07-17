using Jobooki.Domain.Enums;

namespace Jobooki.Persistence.DTOs.Application;

public record ApplicationDto(
    Guid Id,
    Guid JobId,
    Guid ApplicantId,
    Guid ResumeId,
    ApplicationStatus Status,
    DateTime AppliedAt
);