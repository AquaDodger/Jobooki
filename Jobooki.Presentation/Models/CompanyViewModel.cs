using System.ComponentModel.DataAnnotations;

namespace Jobooki.Presentation.Models;

public class CompanyViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "نام شرکت الزامی است")]
    [Display(Name = "نام شرکت")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "توضیحات الزامی است")]
    [Display(Name = "توضیحات")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "وب‌سایت")]
    public string? Website { get; set; }

    [Display(Name = "ایمیل")]
    [EmailAddress]
    public string? Email { get; set; }

    [Required(ErrorMessage = "تلفن الزامی است")]
    [Display(Name = "تلفن")]
    public string PhoneNumber { get; set; } = string.Empty;

    public bool IsApproved { get; set; }
    public CreateBranchViewModel NewBranch { get; set; } = new();
    public List<BranchItemViewModel> Branches { get; set; } = [];
}

public class BranchItemViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

public class CreateBranchViewModel
{
    [Required(ErrorMessage = "نام شعبه الزامی است")]
    [Display(Name = "نام شعبه")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "استان الزامی است")]
    [Display(Name = "استان")]
    public Guid ProvinceId { get; set; }

    [Required(ErrorMessage = "شهر الزامی است")]
    [Display(Name = "شهر")]
    public Guid CityId { get; set; }

    [Required(ErrorMessage = "آدرس الزامی است")]
    [Display(Name = "آدرس")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "تلفن الزامی است")]
    [Display(Name = "تلفن")]
    public string PhoneNumber { get; set; } = string.Empty;
}
