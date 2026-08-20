using Jobooki.Application.Interfaces;
using Jobooki.Domain.Constants;
using Jobooki.Domain.Enums;
using Jobooki.Persistence.Context;
using Jobooki.Persistence.DTOs.Application;
using Jobooki.Persistence.DTOs.Job;
using Jobooki.Presentation.Helpers;
using Jobooki.Presentation.Models;
using Jobooki.Presentation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Jobooki.Presentation.Controllers;

public class JobsController : Controller
{
    private readonly IJobService _jobService;
    private readonly IApplicationService _applicationService;
    private readonly LookupService _lookupService;
    private readonly JobookiDbContext _context;

    public JobsController(
        IJobService jobService,
        IApplicationService applicationService,
        LookupService lookupService,
        JobookiDbContext context)
    {
        _jobService = jobService;
        _applicationService = applicationService;
        _lookupService = lookupService;
        _context = context;
    }

    public async Task<IActionResult> Index(JobSearchViewModel model)
    {
        var search = new JobSearchDto
        {
            Title = model.Title,
            CategoryId = model.CategoryId,
            CityId = model.CityId,
            EmploymentType = model.EmploymentType,
            MinSalary = model.MinSalary,
            MaxSalary = model.MaxSalary
        };

        model.Jobs = await _jobService.SearchAsync(search);
        model.Categories = await _lookupService.GetCategoriesAsync(model.CategoryId);
        model.Cities = await _context.Cities
            .OrderBy(x => x.Name)
            .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name,
                Selected = model.CityId == x.Id
            })
            .ToListAsync();

        return View(model);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var job = await _context.Jobs
            .Include(x => x.Company)
            .Include(x => x.Category)
            .Include(x => x.CompanyBranch)
            .ThenInclude(x => x!.City)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (job is null || job.Status != JobStatus.Active)
            return NotFound();

        var model = new JobDetailsViewModel
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            Salary = job.Salary,
            Deadline = job.Deadline,
            EmploymentType = job.EmploymentType,
            Status = job.Status,
            CompanyName = job.Company.Name,
            CategoryName = job.Category.Name,
            CityName = job.CompanyBranch?.City?.Name,
            BranchAddress = job.CompanyBranch?.Address,
            IsFeatured = job.IsFeatured,
            CanApply = User.IsInRole(AppRoles.JobSeeker)
        };

        if (User.IsInRole(AppRoles.JobSeeker))
        {
            var userId = User.GetUserId();
            model.HasApplied = await _context.Applications
                .AnyAsync(x => x.UserId == userId && x.JobId == id && !x.IsDeleted);
        }

        return View(model);
    }

    [Authorize(Roles = AppRoles.JobSeeker)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(Guid jobId)
    {
        var userId = User.GetUserId();
        var resume = await _context.Resumes
            .FirstOrDefaultAsync(x => x.UserId == userId && !x.IsDeleted);

        if (resume is null)
        {
            TempData["Error"] = "ابتدا رزومه خود را آپلود کنید.";
            return RedirectToAction(nameof(Details), new { id = jobId });
        }

        try
        {
            await _applicationService.ApplyAsync(userId, new CreateApplicationDto(jobId, resume.Id));
            TempData["Success"] = "درخواست شما با موفقیت ثبت شد.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = jobId });
    }
}
