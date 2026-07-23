using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class CompanyBranch : BaseEntity
{
    public CompanyBranch()
    {
    }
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

    public CompanyBranch(string name, Guid companyId, Guid provinceId, Guid cityId, string address, string phonenumber)
    {
        Name = name;
        CompanyId = companyId;
        ProvinceId = provinceId;
        CityId = cityId;
        Address = address;
        PhoneNumber = phonenumber;
        
    }
    
    public override void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Branch name is required.");

        if (CompanyId == Guid.Empty)
            throw new ArgumentException("CompanyId is required.");

        if (ProvinceId == Guid.Empty)
            throw new ArgumentException("ProvinceId is required.");

        if (CityId == Guid.Empty)
            throw new ArgumentException("CityId is required.");

        if (string.IsNullOrWhiteSpace(Address))
            throw new ArgumentException("Address is required.");

        if (string.IsNullOrWhiteSpace(PhoneNumber))
            throw new ArgumentException("Phone number is required.");
    }
}