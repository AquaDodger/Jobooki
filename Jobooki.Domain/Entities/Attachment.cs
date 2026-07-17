using System.ComponentModel.DataAnnotations;
using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class Attachment : BaseEntity
{
    [Key]
    public string FileName { get; set; }
    public string FilePath { get; set; }
    public string Extension { get; set; }
    public long FileSize { get; set; }
    public Guid ResumeId { get; set; }
    public Resume Resume { get; set; }
    public override void Validate()
    {
        
    }
}