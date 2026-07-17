using Jobooki.Domain.Enums;

namespace Jobooki.Persistence.DTOs.Application;

public record ChangeApplicationStatusDto(
    ApplicationStatus Status
);