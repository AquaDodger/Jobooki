using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class Category : BaseEntity
{
    public Category()
    {}
    public string Name { get; set; }

    public List<Job> Jobs { get; set; } = new List<Job>();

    public Category(string name)
    {
        Name = name;
        
        Validate();
    }
    
    public override void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Category name is required.");
    }
}