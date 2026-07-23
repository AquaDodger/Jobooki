using System.ComponentModel.DataAnnotations;
using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class Attachment : BaseEntity
{
    public Attachment()
    {
        
    }
    [Key]
    public string FileName { get; set; }
    public string FilePath { get; set; }
    public string Extension { get; set; }
    public long FileSize { get; set; }
    public Guid ResumeId { get; set; }
    public Resume Resume { get; set; }

    public Attachment(string fileName, string filePath, long fileSize, string extension, Guid resumeId)
    {
        FileName = fileName;
        FilePath = filePath;
        FileSize = fileSize;
        Extension = extension;
        ResumeId = resumeId;
        
    }
    public override void Validate()
    {
        if (string.IsNullOrWhiteSpace(FileName))
            throw new ArgumentException("FileName is required.");

        if (string.IsNullOrWhiteSpace(FilePath))
            throw new ArgumentException("FilePath is required.");

        if (string.IsNullOrWhiteSpace(Extension))
            throw new ArgumentException("Extension is required.");

        if (ResumeId == Guid.Empty)
            throw new ArgumentException("ResumeId is required.");

        if (FileSize <= 0)
            throw new ArgumentException("File size must be greater than zero.");
    }
    
}