namespace Jobooki.Application.DTOs.Company;

public record UpdateCompanyDto(
    string Name,
    string Description,
    string? Website,
    string? Email,
    string PhoneNumber,
    string? LogoPath
);