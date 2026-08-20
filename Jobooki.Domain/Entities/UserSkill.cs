using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class UserSkill : BaseEntity
/// <summary>
/// Intermediate table between <c>User</c> & <c>Skill</c>
/// </summary>
{
    public UserSkill()
    {
        
    }
    public Guid UserId { get; set; }
    public Guid SkillId { get; set; }
    public Skill Skill { get; set; }
    public User User { get; set; } 
    
    public override void Validate()
    {
        if (UserId == Guid.Empty)
            throw new ArgumentException("UserId is required.");

        if (SkillId == Guid.Empty)
            throw new ArgumentException("SkillId is required.");
    }
}