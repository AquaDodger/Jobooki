using System.Security.Claims;
using Jobooki.Application.Interfaces;
using Jobooki.Domain.Common;
using Jobooki.Domain.Constants;
using Jobooki.Persistence.DTOs.Job;
using Jobooki.Persistence.DTOs.Resume;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobooki.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = AppRoles.JobSeeker)]
public class JobSeekerController : ControllerBase
{
    private readonly IJobSeekerService _jobSeekerService;

    public JobSeekerController(IJobSeekerService jobSeekerService)
    {
        _jobSeekerService = jobSeekerService;
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _jobSeekerService.GetProfileAsync(userId);
        return Ok(result);
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(UpdateJobSeekerProfileDto dto)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _jobSeekerService.UpdateProfileAsync(userId, dto);
        return Ok(ApiResponse<string>.Ok("Success"));
    }
    
    [HttpGet("resume")]
    public async Task<IActionResult> GetResume()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var resume = await _jobSeekerService.GetResumeAsync(userId);
        if (resume == null)
            return NotFound();

        return Ok(resume);
    }
    
    [HttpPost("resume")]
    public async Task<IActionResult> UploadResume(
        [FromForm] UploadResumeDto dto)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _jobSeekerService.UploadResumeAsync(userId, dto);
        return Ok();
    }
    
    [HttpDelete("resume")]
    public async Task<IActionResult> DeleteResume()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _jobSeekerService.DeleteResumeAsync(userId);
        return Ok(ApiResponse<string>.Ok("Success"));
    }
}