using Jobooki.Application.Interfaces;
using Jobooki.Persistence.DTOs.Job;
using Jobooki.Presentation.Models;
using Jobooki.Presentation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Jobooki.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly IJobService _jobService;
    private readonly LookupService _lookupService;

    public HomeController(IJobService jobService, LookupService lookupService)
    {
        _jobService = jobService;
        _lookupService = lookupService;
    }

    public async Task<IActionResult> Index()
    {
        var jobs = await _jobService.GetActiveJobsAsync();
        ViewBag.FeaturedJobs = jobs.Where(x => x.Deadline >= DateTime.Today).Take(6).ToList();
        ViewBag.TotalJobs = jobs.Count;
        ViewBag.Categories = await _lookupService.GetCategoriesAsync();
        ViewBag.Cities = await _lookupService.GetCitiesAsync();
        ViewBag.EmployersCount = await _lookupService.GetCompaniesCountAsync();
        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
