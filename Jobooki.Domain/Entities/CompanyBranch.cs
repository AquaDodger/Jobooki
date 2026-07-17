using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class CompanyBranch : BaseEntity
{
    public string Name { get; set; }

    public Guid CompanyId { get; set; }
    public Company Company { get; set; }

    public Guid ProvinceId { get; set; }
    public Province Province { get; set; }

    public Guid CityId { get; set; }
    public City City { get; set; }

    public string Address { get; set; }
    public string PhoneNumber { get; set; }

    public List<Job> Jobs { get; set; } = new List<Job>();
    
    public override void Validate()
    {
        
    }
}