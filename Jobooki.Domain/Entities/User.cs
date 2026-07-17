using Jobooki.Domain.Constants;
using Jobooki.Domain.Enums;
using Jobooki.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Jobooki.Domain.Entities;

public sealed class User : IdentityUser<Guid>, IAuditableEntity
{
    public User()
    {
    }

    public User(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        DateOnly birthDate
        )
    {
        FirstName = firstName;
        LastName = lastName;

        Email = email;
        UserName = email;

        PhoneNumber = phoneNumber;
        BirthDate = birthDate;
      

        Validate();
    }

    public User(string dtoFirstName, string dtoLastName, string dtoEmail, string dtoPhoneNumber) 
    {
        throw new NotImplementedException();
    }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string FullName => $"{FirstName} {LastName}";
    public DateOnly BirthDate { get; set; }
    public Guid? ProvinceId { get; set; }
    public Guid? CityId { get; set; }
    public Province? Province { get; set; }
    public City? City { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsApproved { get; set; } = false;
    public List<Job> Jobs { get; private set; } = new();
    public List<Resume> Resumes { get; private set; } = new();
    public List<Application> Applications { get; private set; } = new();
    public List<UserSkill> UserSkills { get; private set; } = new();
    public List<Notification> Notifications { get; private set; } = new();
    public Guid? CompanyId { get; set; }
    public Company? Company { get; set; }

    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(FirstName))
            throw new Exception("FirstName is required.");

        if (string.IsNullOrWhiteSpace(LastName))
            throw new Exception("LastName is required.");
        
        if (string.IsNullOrWhiteSpace(PhoneNumber))
            throw new ArgumentException("Phone number is required.");
        
        if (PhoneNumber.Length != 11)
            throw new ArgumentException("Invalid phone number.");
    }
}