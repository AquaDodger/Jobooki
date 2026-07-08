using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class City : BaseEntity
{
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
        
    }
}