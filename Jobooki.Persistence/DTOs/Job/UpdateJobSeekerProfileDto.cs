namespace Jobooki.Persistence.DTOs.Job;

public class UpdateJobSeekerProfileDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public DateOnly BirthDate { get; set; }
    public Guid? ProvinceId { get; set; }
    public Guid? CityId { get; set; }
}