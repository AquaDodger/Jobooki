using Microsoft.AspNetCore.Http;

namespace Jobooki.Persistence.DTOs.Resume;

public class UploadResumeDto
{
    public string Title { get; set; } = null!;

    public string Summary { get; set; } = null!;

    public IFormFile File { get; set; } = null!;
}