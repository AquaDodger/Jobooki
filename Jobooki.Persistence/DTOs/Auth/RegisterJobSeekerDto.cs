namespace Jobooki.Application.DTOs.Auth;

public record RegisterJobSeekerDto(
    string UserName,
    string FirstName,
    string LastName,
    string Email,
    string Password,
    DateTime BirthDate,
    Guid ProvinceId,
    Guid CityId,
    string PhoneNumber
);