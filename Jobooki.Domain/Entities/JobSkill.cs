using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class JobSkill : BaseEntity
{
    public JobSkill()
    {
        
    }
    //جدول واسط بین Job و Skill
    //m - m
    public Guid JobId { get; set; }
    
    public Guid SkillId { get; set; }
    public Skill Skill { get; set; }
    public Job Job { get; set; }

    public JobSkill(Guid jobId, Guid skillId)
    {
        JobId = jobId;
        SkillId = skillId;
    }
    
    public override void Validate()
    {
        if (JobId == Guid.Empty)
            throw new ArgumentException("JobId is required.");

        if (SkillId == Guid.Empty)
            throw new ArgumentException("SkillId is required.");
    }
}