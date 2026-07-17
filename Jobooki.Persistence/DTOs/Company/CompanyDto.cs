namespace Jobooki.Application.DTOs.Company;

public record CompanyDto(
    Guid Id,
    string Name,
    string Description,
    string? Website,
    string? Email,
    string PhoneNumber,
    string? LogoPath
);