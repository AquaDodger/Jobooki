using System.ComponentModel.DataAnnotations;

namespace Jobooki.Presentation.Models;

public class ResumeViewModel
{
    [Required(ErrorMessage = "عنوان رزومه الزامی است")]
    [Display(Name = "عنوان رزومه")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "خلاصه رزومه الزامی است")]
    [Display(Name = "خلاصه")]
    public string Summary { get; set; } = string.Empty;

    [Display(Name = "فایل رزومه")]
    public IFormFile? File { get; set; }

    public bool HasResume { get; set; }
    public Guid? ResumeId { get; set; }
}
