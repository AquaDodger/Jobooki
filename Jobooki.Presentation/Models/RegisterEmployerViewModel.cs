using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Jobooki.Presentation.Models;

public class RegisterEmployerViewModel
{
    [Required(ErrorMessage = "نام کاربری الزامی است")]
    [Display(Name = "نام کاربری")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام الزامی است")]
    [Display(Name = "نام")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام خانوادگی الزامی است")]
    [Display(Name = "نام خانوادگی")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "ایمیل الزامی است")]
    [EmailAddress(ErrorMessage = "فرمت ایمیل نامعتبر است")]
    [Display(Name = "ایمیل")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "رمز عبور الزامی است")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "رمز عبور باید حداقل ۸ کاراکتر باشد")]
    [DataType(DataType.Password)]
    [Display(Name = "رمز عبور")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "تکرار رمز عبور الزامی است")]
    [Compare(nameof(Password), ErrorMessage = "رمز عبور و تکرار آن یکسان نیستند")]
    [DataType(DataType.Password)]
    [Display(Name = "تکرار رمز عبور")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "تاریخ تولد الزامی است")]
    [Display(Name = "تاریخ تولد")]
    [DataType(DataType.Date)]
    public DateTime BirthDate { get; set; } = DateTime.Today.AddYears(-30);

    [Required(ErrorMessage = "استان الزامی است")]
    [Display(Name = "استان")]
    public Guid ProvinceId { get; set; }

    [Required(ErrorMessage = "شهر الزامی است")]
    [Display(Name = "شهر")]
    public Guid CityId { get; set; }

    [Required(ErrorMessage = "شماره موبایل الزامی است")]
    [RegularExpression(@"^09\d{9}$", ErrorMessage = "شماره موبایل نامعتبر است")]
    [Display(Name = "شماره موبایل")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام شرکت الزامی است")]
    [Display(Name = "نام شرکت")]
    public string CompanyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "توضیحات شرکت الزامی است")]
    [Display(Name = "توضیحات شرکت")]
    public string CompanyDescription { get; set; } = string.Empty;

    [Required(ErrorMessage = "تلفن شرکت الزامی است")]
    [Display(Name = "تلفن شرکت")]
    public string CompanyPhoneNumber { get; set; } = string.Empty;

    [Display(Name = "وب‌سایت")]
    [Url(ErrorMessage = "آدرس وب‌سایت نامعتبر است")]
    public string? Website { get; set; }

    public List<SelectListItem> Provinces { get; set; } = [];
    public List<SelectListItem> Cities { get; set; } = [];
}
