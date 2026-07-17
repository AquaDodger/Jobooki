using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Jobooki.Application.DTOs.Job;
using Jobooki.Application.Interfaces;
using Jobooki.Domain.Constants;
using Jobooki.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobooki.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = AppRoles.Employer)]
public class JobController(IJobService jobService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateJobDto dto)
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await jobService.CreateAsync(employerId, dto);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateJobDto dto)
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await jobService.UpdateAsync(employerId, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await jobService.DeleteAsync(employerId, id);
        return NoContent();
    }

    [HttpGet("my-jobs")]
    public async Task<IActionResult> GetMyJobs()
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await jobService.GetMyJobsAsync(employerId));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Details(Guid id)
    {
        return Ok(await jobService.GetDetailsAsync(id));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeJobStatusDto dto)
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await jobService.ChangeStatusAsync(
            employerId,
            id,
            dto.Status);

        return NoContent();
    }

}