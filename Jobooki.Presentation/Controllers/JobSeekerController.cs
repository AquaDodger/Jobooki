using Jobooki.Application.Interfaces;
using Jobooki.Domain.Constants;
using Jobooki.Persistence.Context;
using Jobooki.Persistence.DTOs.Job;
using Jobooki.Persistence.DTOs.Resume;
using Jobooki.Presentation.Helpers;
using Jobooki.Presentation.Models;
using Jobooki.Presentation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Jobooki.Presentation.Controllers;

[Authorize(Roles = AppRoles.JobSeeker)]
public class JobSeekerController : Controller
{
    private readonly IJobSeekerService _jobSeekerService;
    private readonly IApplicationService _applicationService;
    private readonly LookupService _lookupService;
    private readonly JobookiDbContext _context;

    public JobSeekerController(
        IJobSeekerService jobSeekerService,
        IApplicationService applicationService,
        LookupService lookupService,
        JobookiDbContext context)
    {
        _jobSeekerService = jobSeekerService;
        _applicationService = applicationService;
        _lookupService = lookupService;
        _context = context;
    }

    public async Task<IActionResult> Profile()
    {
        var userId = User.GetUserId();
        var profile = await _jobSeekerService.GetProfileAsync(userId);

        var model = new ProfileViewModel
        {
            Id = profile.Id,
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            Email = profile.Email,
            PhoneNumber = profile.PhoneNumber,
            BirthDate = profile.BirthDate,
            ProvinceId = profile.ProvinceId,
            CityId = profile.CityId,
            Provinces = await _lookupService.GetProvincesAsync(profile.ProvinceId),
            Cities = profile.ProvinceId.HasValue
                ? await _lookupService.GetCitiesAsync(profile.ProvinceId.Value, profile.CityId)
                : []
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        model.Provinces = await _lookupService.GetProvincesAsync(model.ProvinceId);
        if (model.ProvinceId.HasValue)
            model.Cities = await _lookupService.GetCitiesAsync(model.ProvinceId.Value, model.CityId);

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _jobSeekerService.UpdateProfileAsync(User.GetUserId(), new UpdateJobSeekerProfileDto
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                ProvinceId = model.ProvinceId,
                CityId = model.CityId
            });

            TempData["Success"] = "پروفایل با موفقیت به‌روزرسانی شد.";
            return RedirectToAction(nameof(Profile));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    public async Task<IActionResult> Resume()
    {
        var userId = User.GetUserId();
        var model = new ResumeViewModel();

        var resume = await _jobSeekerService.GetResumeAsync(userId);
        if (resume is not null)
        {
            model.Title = resume.Title;
            model.Summary = resume.Summary;
            model.HasResume = true;
            model.ResumeId = resume.Id;
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resume(ResumeViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _jobSeekerService.UploadResumeAsync(User.GetUserId(), new UploadResumeDto
            {
                Title = model.Title,
                Summary = model.Summary,
                File = model.File ?? new FormFile(Stream.Null, 0, 0, "File", "empty.pdf")
            });

            TempData["Success"] = "رزومه با موفقیت ذخیره شد.";
            return RedirectToAction(nameof(Resume));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteResume()
    {
        try
        {
            await _jobSeekerService.DeleteResumeAsync(User.GetUserId());
            TempData["Success"] = "رزومه حذف شد.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Resume));
    }

    public async Task<IActionResult> Applications()
    {
        var userId = User.GetUserId();
        var applications = await _applicationService.GetUserApplicationsAsync(userId);

        var model = new List<ApplicationItemViewModel>();
        foreach (var app in applications)
        {
            var job = await _context.Jobs
                .Include(x => x.Company)
                .FirstOrDefaultAsync(x => x.Id == app.JobId);

            model.Add(new ApplicationItemViewModel
            {
                Id = app.Id,
                JobId = app.JobId,
                JobTitle = job?.Title ?? "-",
                CompanyName = job?.Company.Name ?? "-",
                Status = app.Status,
                AppliedAt = app.AppliedAt
            });
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelApplication(Guid id)
    {
        try
        {
            await _applicationService.CancelAsync(User.GetUserId(), id);
            TempData["Success"] = "درخواست لغو شد.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Applications));
    }
}
