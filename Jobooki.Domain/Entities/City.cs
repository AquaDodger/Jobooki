using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class City : BaseEntity
{
    public City()
    {
    }
    public City(Guid id)
    {}
    public City(string name, Guid provinceId)
    {
        Name = name;
        ProvinceId = provinceId;
        
        Validate();
    }
    public string Name { get; set; }
    public Guid ProvinceId { get; set; }
    public Province Province { get; set; }
    public List<User> Users { get; set; } = new();
    
    public override void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("City name is required.");

        if (ProvinceId == Guid.Empty)
            throw new ArgumentException("ProvinceId is required.");
    }
}