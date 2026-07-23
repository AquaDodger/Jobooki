namespace Jobooki.Persistence.DTOs.Job;

public record JobSeekerProfileDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateOnly BirthDate,
    Guid? ProvinceId,
    Guid? CityId
);