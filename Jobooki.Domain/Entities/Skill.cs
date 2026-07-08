using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class Skill : BaseEntity
{
    public Skill(string name)
    {
        Name = name;
    }
    public string Name { get; set; }
    public List<UserSkill> UserSkills { get; set; } = new();
    public List<JobSkill> JobSkills { get; set; } = new();
    public override void Validate()
    {
        
    }
}