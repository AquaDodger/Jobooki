using System.Security.Claims;
using Jobooki.Application.DTOs.Auth;
using Jobooki.Application.Interfaces;
using Jobooki.Domain.Constants;
using Jobooki.Domain.Entities;
using Jobooki.Presentation.Models;
using Jobooki.Presentation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Jobooki.Presentation.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IAuthService _authService;
    private readonly LookupService _lookupService;

    public AccountController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        IAuthService authService,
        LookupService lookupService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _authService = authService;
        _lookupService = lookupService;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToLocal(returnUrl);

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.UserNameOrEmail)
                   ?? await _userManager.FindByNameAsync(model.UserNameOrEmail);

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "نام کاربری یا رمز عبور اشتباه است.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "نام کاربری یا رمز عبور اشتباه است.");
            return View(model);
        }

        await _signInManager.SignOutAsync();
        var claims = new List<Claim>
        {
            new(AppClaims.IsApproved, user.IsApproved.ToString())
        };
        await _signInManager.SignInWithClaimsAsync(user, model.RememberMe, claims);

        return RedirectToLocal(returnUrl);
    }

    [HttpGet]
    public async Task<IActionResult> RegisterJobSeeker()
    {
        var model = new RegisterJobSeekerViewModel
        {
            Provinces = await _lookupService.GetProvincesAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterJobSeeker(RegisterJobSeekerViewModel model)
    {
        model.Provinces = await _lookupService.GetProvincesAsync(model.ProvinceId);
        if (model.ProvinceId != Guid.Empty)
            model.Cities = await _lookupService.GetCitiesAsync(model.ProvinceId, model.CityId);

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _authService.RegisterJobSeekerAsync(new RegisterJobSeekerDto(
                model.UserName,
                model.FirstName,
                model.LastName,
                model.Email,
                model.Password,
                model.BirthDate,
                model.ProvinceId,
                model.CityId,
                model.PhoneNumber));

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is not null)
            {
                var claims = new List<Claim>
                {
                    new(AppClaims.IsApproved, user.IsApproved.ToString())
                };
                await _signInManager.SignInWithClaimsAsync(user, false, claims);
            }

            TempData["Success"] = "ثبت‌نام با موفقیت انجام شد. خوش آمدید!";
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> RegisterEmployer()
    {
        var model = new RegisterEmployerViewModel
        {
            Provinces = await _lookupService.GetProvincesAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterEmployer(RegisterEmployerViewModel model)
    {
        model.Provinces = await _lookupService.GetProvincesAsync(model.ProvinceId);
        if (model.ProvinceId != Guid.Empty)
            model.Cities = await _lookupService.GetCitiesAsync(model.ProvinceId, model.CityId);

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _authService.RegisterEmployerAsync(new RegisterEmployerDto(
                model.UserName,
                model.FirstName,
                model.LastName,
                model.Email,
                model.Password,
                model.BirthDate,
                model.ProvinceId,
                model.CityId,
                model.PhoneNumber,
                model.CompanyName,
                model.CompanyDescription,
                model.CompanyPhoneNumber,
                model.Website));

            TempData["Success"] = "ثبت‌نام کارفرما انجام شد. پس از تأیید ادمین می‌توانید آگهی منتشر کنید.";
            return RedirectToAction(nameof(Login));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetCities(Guid provinceId)
    {
        var cities = await _lookupService.GetCitiesAsync(provinceId);
        return Json(cities.Select(x => new { x.Value, x.Text }));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        if (User.IsInRole(AppRoles.Admin))
            return RedirectToAction("Index", "Admin");
        if (User.IsInRole(AppRoles.Employer))
            return RedirectToAction("Index", "Employer");
        if (User.IsInRole(AppRoles.JobSeeker))
            return RedirectToAction("Profile", "JobSeeker");

        return RedirectToAction("Index", "Home");
    }
}
