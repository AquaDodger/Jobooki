using System.ComponentModel.DataAnnotations;

namespace Jobooki.Presentation.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "نام کاربری یا ایمیل الزامی است")]
    [Display(Name = "نام کاربری یا ایمیل")]
    public string UserNameOrEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "رمز عبور الزامی است")]
    [DataType(DataType.Password)]
    [Display(Name = "رمز عبور")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "مرا به خاطر بسپار")]
    public bool RememberMe { get; set; }
}
