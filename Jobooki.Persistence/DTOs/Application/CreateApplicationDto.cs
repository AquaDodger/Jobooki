namespace Jobooki.Persistence.DTOs.Application;

public record CreateApplicationDto(
    Guid JobId,
    Guid ResumeId
);