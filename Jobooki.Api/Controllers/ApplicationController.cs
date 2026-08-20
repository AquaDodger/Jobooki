using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Jobooki.Application.Interfaces;
using Jobooki.Domain.Common;
using Jobooki.Persistence.DTOs.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobooki.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApplicationController(IApplicationService applicationService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Apply(CreateApplicationDto dto)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await applicationService.ApplyAsync(userId, dto);
        return Ok();
    }
    
    [HttpGet("user-applications")]
    public async Task<IActionResult> GetUserApplications()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await applicationService.GetUserApplicationsAsync(userId);
        return Ok(result);
    }
    
    [HttpGet("employer-applications")]
    public async Task<IActionResult> GetEmployerApplications()
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await applicationService.GetEmployerApplicationsAsync(employerId);
        return Ok(result);
    }
    
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        ChangeApplicationStatusDto dto)
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await applicationService.ChangeStatusAsync(
            employerId,
            id,
            dto.Status);
        return Ok(ApiResponse<string>.Ok("Success"));
    }
    
    [HttpPatch("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await applicationService.CancelAsync(userId, id);

        return Ok(ApiResponse<string>.Ok("Success"));
    }
    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetDetails(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await applicationService.GetDetailsAsync(userId, id);

        return Ok(ApiResponse<string>.Ok("Success"));
    }
}