using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Jobooki.Application.Interfaces;
using Jobooki.Domain.Common;
using Jobooki.Domain.Constants;
using Jobooki.Domain.Enums;
using Jobooki.Persistence.DTOs.Job;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobooki.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployerJobController : Controller
{
    private readonly IJobService _jobService;


    public EmployerJobController(IJobService jobService)
    {
        _jobService = jobService;
    }
    
    public async Task<IActionResult> Index()
    {
        var employerId = Guid.Parse(
            User.FindFirst("UserId")!.Value);
        var jobs = await _jobService.GetEmployerJobs(employerId);
        
        return View(jobs);
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(CreateJobDto dto)
    {
        var employerId = Guid.Parse(
            User.FindFirst("UserId")!.Value);
        await _jobService.CreateAsync(employerId, dto);
        
        return RedirectToAction(nameof(Index));
    }
    
    [HttpPost]
    public async Task<IActionResult> Edit(UpdateJobDto dto)
    {
        var employerId = Guid.Parse(
            User.FindFirst("UserId")!.Value);
        await _jobService.UpdateAsync(employerId, dto);


        return RedirectToAction(nameof(Index));
    }
    
    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        var employerId = Guid.Parse(
            User.FindFirst("UserId")!.Value);
        await _jobService.DeleteAsync(employerId, id);
        
        return RedirectToAction(nameof(Index));
    }
}