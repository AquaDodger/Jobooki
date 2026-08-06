using System.ComponentModel.DataAnnotations;
using Jobooki.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Jobooki.Presentation.Models;

public class EditJobViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "عنوان شغل الزامی است")]
    [Display(Name = "عنوان شغل")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "توضیحات الزامی است")]
    [Display(Name = "توضیحات")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "حقوق الزامی است")]
    [Display(Name = "حقوق (تومان)")]
    public decimal Salary { get; set; }

    [Required(ErrorMessage = "نوع همکاری الزامی است")]
    [Display(Name = "نوع همکاری")]
    public EmploymentType EmploymentType { get; set; }

    [Required(ErrorMessage = "دسته‌بندی الزامی است")]
    [Display(Name = "دسته‌بندی")]
    public Guid CategoryId { get; set; }

    [Required(ErrorMessage = "شعبه الزامی است")]
    [Display(Name = "شعبه")]
    public Guid CompanyBranchId { get; set; }

    [Required(ErrorMessage = "مهلت ثبت‌نام الزامی است")]
    [Display(Name = "مهلت ثبت‌نام")]
    [DataType(DataType.Date)]
    public DateTime Deadline { get; set; }

    public JobStatus Status { get; set; }

    public List<SelectListItem> Categories { get; set; } = [];
    public List<SelectListItem> Branches { get; set; } = [];
}
