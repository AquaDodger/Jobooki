using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class Province : BaseEntity
{
    public Province(string name)
    {
        Name = name;
        Validate();
    }
    public string Name { get; set; }
    public List<City> Cities { get; set; } = new();
    public List<User> Users { get; set; } = new();
    
    public override void Validate()
    {
        
    }
}