using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Jobooki.Presentation.Models;

public class ProfileViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "نام الزامی است")]
    [Display(Name = "نام")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام خانوادگی الزامی است")]
    [Display(Name = "نام خانوادگی")]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "ایمیل")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "شماره موبایل الزامی است")]
    [RegularExpression(@"^09\d{9}$", ErrorMessage = "شماره موبایل نامعتبر است")]
    [Display(Name = "شماره موبایل")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Display(Name = "تاریخ تولد")]
    [DataType(DataType.Date)]
    public DateOnly BirthDate { get; set; }

    [Required(ErrorMessage = "استان الزامی است")]
    [Display(Name = "استان")]
    public Guid? ProvinceId { get; set; }

    [Required(ErrorMessage = "شهر الزامی است")]
    [Display(Name = "شهر")]
    public Guid? CityId { get; set; }

    public List<SelectListItem> Provinces { get; set; } = [];
    public List<SelectListItem> Cities { get; set; } = [];
}
