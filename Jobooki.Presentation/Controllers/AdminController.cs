using Jobooki.Application.Interfaces;
using Jobooki.Domain.Constants;
using Jobooki.Presentation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobooki.Presentation.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class AdminController : Controller
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public async Task<IActionResult> Index()
    {
        var stats = await _adminService.GetDashboardAsync();
        var employers = await _adminService.GetEmployersAsync();

        var model = new AdminDashboardViewModel
        {
            Stats = stats,
            PendingEmployers = employers.Where(x => !x.IsApproved).Take(5).ToList()
        };

        return View(model);
    }

    public async Task<IActionResult> Employers()
    {
        var employers = await _adminService.GetEmployersAsync();
        return View(employers);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveEmployer(Guid id)
    {
        try
        {
            await _adminService.ApproveEmployerAsync(id);
            TempData["Success"] = "کارفرما تأیید شد.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Employers));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectEmployer(Guid id)
    {
        try
        {
            await _adminService.RejectEmployerAsync(id);
            TempData["Success"] = "کارفرما رد شد.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Employers));
    }

    public async Task<IActionResult> JobSeekers()
    {
        var jobSeekers = await _adminService.GetJobSeekersAsync();
        return View(jobSeekers);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActivateJobSeeker(Guid id)
    {
        await _adminService.ActivateJobSeekerAsync(id);
        TempData["Success"] = "کارجو فعال شد.";
        return RedirectToAction(nameof(JobSeekers));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeactivateJobSeeker(Guid id)
    {
        await _adminService.DeactivateJobSeekerAsync(id);
        TempData["Success"] = "کارجو غیرفعال شد.";
        return RedirectToAction(nameof(JobSeekers));
    }

    public async Task<IActionResult> Jobs()
    {
        var jobs = await _adminService.GetJobsAsync();
        return View(jobs);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActivateJob(Guid id)
    {
        await _adminService.ActivateJobAsync(id);
        TempData["Success"] = "آگهی فعال شد.";
        return RedirectToAction(nameof(Jobs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeactivateJob(Guid id)
    {
        await _adminService.DeactivateJobAsync(id);
        TempData["Success"] = "آگهی غیرفعال شد.";
        return RedirectToAction(nameof(Jobs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FeatureJob(Guid id)
    {
        await _adminService.FeatureJobAsync(id, null);
        TempData["Success"] = "آگهی ویژه شد.";
        return RedirectToAction(nameof(Jobs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnFeatureJob(Guid id)
    {
        try
        {
            await _adminService.UnFeatureJobAsync(id);
            TempData["Success"] = "آگهی از ویژه حذف شد.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Jobs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteJob(Guid id)
    {
        await _adminService.DeleteJobAsync(id);
        TempData["Success"] = "آگهی حذف شد.";
        return RedirectToAction(nameof(Jobs));
    }
}
