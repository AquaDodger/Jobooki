namespace Jobooki.Application.DTOs.Auth;

public record RegisterEmployerDto(
    string UserName,
    string FirstName,
    string LastName,
    string Email,
    string Password,
    DateTime BirthDate,
    Guid ProvinceId,
    Guid CityId,
    string PhoneNumber,

    string CompanyName,
    string CompanyDescription,
    string CompanyPhoneNumber,
    string? Website
);