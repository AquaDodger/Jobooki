using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Jobooki.Application.Interfaces;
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
    
    [HttpGet("my")]
    public async Task<IActionResult> MyApplications()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await applicationService.GetMyApplicationsAsync(userId);

        return Ok(result);
    }
    
    [HttpGet("company")]
    public async Task<IActionResult> CompanyApplications()
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await applicationService.GetCompanyApplicationsAsync(employerId);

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

        return NoContent();
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await applicationService.DeleteAsync(userId, id);

        return NoContent();
    }
}