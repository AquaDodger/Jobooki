using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class Company : BaseEntity
{
    public Company()
    {
    }

    public Company(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public string Name { get; set; }
    public string Description { get; set; }
    public string? Website { get; set; }
    public string? Email { get; set; }
    public string PhoneNumber { get; set; }
    public string? LogoPath { get; set; }

    public List<User> Employers { get; set; } = new List<User>();
    public List<CompanyBranch> Branches { get; set; } = new List<CompanyBranch>();
    public List<Order> Orders { get; set; } = new List<Order>();
    
    public List<Job> Jobs { get; set; } = new();
    
    public override void Validate()
    {
        
    }
}