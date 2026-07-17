using System;
using System.Threading.Tasks;
using Jobooki.Application.DTOs.Auth;
using Jobooki.Application.Interfaces;
using Jobooki.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobooki.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register-jobseeker")]
    public async Task<IActionResult> RegisterJobSeeker(RegisterJobSeekerDto dto)
    {
        return Ok(await _authService.RegisterCandidateAsync(dto));
    }

    [HttpPost("register-employer")]
    public async Task<IActionResult> RegisterEmployer(RegisterEmployerDto dto)
    {
        return Ok(await _authService.RegisterEmployerAsync(dto));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        return Ok(await _authService.LoginAsync(dto));
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPatch("approve/{userId:guid}")]
    public async Task<IActionResult> Approve(Guid userId)
    {
        await _authService.ApproveEmployerAsync(userId);
        return NoContent();
    }
}