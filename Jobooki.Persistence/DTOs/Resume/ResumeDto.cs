namespace Jobooki.Persistence.DTOs.Resume;

public record ResumeDto(
    Guid Id,
    string Title,
    string Summary,
    string FileName,
    string FilePath
);