using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class Skill : BaseEntity
{
    public Skill()
    {
    }
    public Skill(string name)
    {
        Name = name;
    }
    public string Name { get; set; }
    public List<UserSkill> UserSkills { get; set; } = new();
    public List<JobSkill> JobSkills { get; set; } = new();
    public override void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Skill name is required.");
    }
}