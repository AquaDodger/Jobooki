using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; }

    public List<Job> Jobs { get; set; } = new List<Job>();
    
    public override void Validate()
    {
        
    }
}