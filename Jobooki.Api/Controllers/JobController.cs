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
public class JobController(IJobService jobService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("public")]
    public async Task<IActionResult> GetActiveJobs()
    {
        return Ok(await jobService.GetActiveJobsAsync());
    }

    [AllowAnonymous]
    [HttpPost("search")]
    public async Task<IActionResult> Search(JobSearchDto dto)
    {
        return Ok(await jobService.SearchAsync(dto));
    }

    [AllowAnonymous]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetJobDetails(Guid id)
    {
        return Ok(await jobService.GetJobDetailsAsync(id));
    }
    
    [Authorize(Roles = AppRoles.Employer)]
    [HttpPost]
    public async Task<IActionResult> Create(CreateJobDto dto)
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await jobService.CreateAsync(employerId, dto);
        return Ok();
    }

    [Authorize(Roles = AppRoles.Employer)]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(UpdateJobDto dto)
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await jobService.UpdateAsync(employerId, dto);
        return Ok(ApiResponse<string>.Ok("Success"));
    }

    [Authorize(Roles = AppRoles.Employer)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await jobService.DeleteAsync(employerId, id);
        return Ok(ApiResponse<string>.Ok("Success"));
    }

    [Authorize(Roles = AppRoles.Employer)]
    [HttpGet("employer-jobs")]
    public async Task<IActionResult> GetEmployerJobs()
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await jobService.GetEmployerJobs(employerId));
    }

    [Authorize(Roles = AppRoles.Employer)]
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] ChangeJobStatusDto dto)
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await jobService.ChangeStatusAsync(
            employerId,
            id,
            dto.Status);

        return Ok(ApiResponse<string>.Ok("Success"));
    }
}