using Jobooki.Application.Interfaces;
using Jobooki.Domain.Common;
using Jobooki.Domain.Constants;
using Jobooki.Persistence.DTOs.Job;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobooki.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = AppRoles.Admin)]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    #region Dashboard

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        return Ok(await _adminService.GetDashboardAsync());
    }

    #endregion

    #region Employers

    [HttpGet("employers")]
    public async Task<IActionResult> GetEmployers()
    {
        return Ok(await _adminService.GetEmployersAsync());
    }

    [HttpGet("employers/{id:guid}")]
    public async Task<IActionResult> GetEmployer(Guid id)
    {
        return Ok(await _adminService.GetEmployerAsync(id));
    }

    [HttpPut("employers/{id:guid}/approve")]
    public async Task<IActionResult> ApproveEmployer(Guid id)
    {
        await _adminService.ApproveEmployerAsync(id);
        return Ok(ApiResponse<string>.Ok("Operation completed successfully."));
    }

    [HttpPut("employers/{id:guid}/reject")]
    public async Task<IActionResult> RejectEmployer(Guid id)
    {
        await _adminService.RejectEmployerAsync(id);
        return Ok(ApiResponse<string>.Ok("Operation completed successfully."));
    }

    #endregion

    #region JobSeekers

    [HttpGet("jobseekers")]
    public async Task<IActionResult> GetJobSeekers()
    {
        return Ok(await _adminService.GetJobSeekersAsync());
    }

    [HttpGet("jobseekers/{id:guid}")]
    public async Task<IActionResult> GetJobSeeker(Guid id)
    {
        return Ok(await _adminService.GetJobSeekerAsync(id));
    }

    [HttpPut("jobseekers/{id:guid}/activate")]
    public async Task<IActionResult> ActivateJobSeeker(Guid id)
    {
        await _adminService.ActivateJobSeekerAsync(id);

        return Ok(ApiResponse<string>.Ok("Operation completed successfully."));
    }

    [HttpPut("jobseekers/{id:guid}/deactivate")]
    public async Task<IActionResult> DeactivateJobSeeker(Guid id)
    {
        await _adminService.DeactivateJobSeekerAsync(id);

        return Ok(ApiResponse<string>.Ok("Operation completed successfully."));
    }

    #endregion

    #region Jobs

    [HttpGet("jobs")]
    public async Task<IActionResult> GetJobs()
    {
        return Ok(await _adminService.GetJobsAsync());
    }

    [HttpGet("jobs/{id:guid}")]
    public async Task<IActionResult> GetJob(Guid id)
    {
        return Ok(await _adminService.GetJobAsync(id));
    }

    [HttpPut("jobs/{id:guid}/activate")]
    public async Task<IActionResult> ActivateJob(Guid id)
    {
        await _adminService.ActivateJobAsync(id);

        return Ok(ApiResponse<string>.Ok("Operation completed successfully."));
    }

    [HttpPut("jobs/{id:guid}/deactivate")]
    public async Task<IActionResult> DeactivateJob(Guid id)
    {
        await _adminService.DeactivateJobAsync(id);

        return Ok(ApiResponse<string>.Ok("Operation completed successfully."));
    }

    [HttpPut("jobs/{id:guid}/feature")]
    public async Task<IActionResult> FeatureJob(Guid id,
        SetFeaturedJobDto dto)
    {
        await _adminService.FeatureJobAsync(id, dto.FeaturedUntil);
        return Ok(ApiResponse<string>.Ok("Operation completed successfully."));
    }

    [HttpPut("jobs/{id:guid}/unfeature")]
    public async Task<IActionResult> UnFeatureJob(Guid id)
    {
        await _adminService.UnFeatureJobAsync(id);

        return Ok(ApiResponse<string>.Ok("Operation completed successfully."));
    }

    [HttpDelete("jobs/{id:guid}")]
    public async Task<IActionResult> DeleteJob(Guid id)
    {
        await _adminService.DeleteJobAsync(id);
        return Ok(ApiResponse<string>.Ok("Operation completed successfully."));
    }

    #endregion
}