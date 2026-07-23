using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Jobooki.Application.DTOs.Company;
using Jobooki.Application.Interfaces;
using Jobooki.Domain.Common;
using Jobooki.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobooki.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = AppRoles.Employer)]
public class CompanyController : ControllerBase
{
    private readonly ICompanyService _companyService;

    public CompanyController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCompanyProfile()
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _companyService.GetCompanyProfileAsync(employerId);
        return Ok(ApiResponse<CompanyDto>.Ok(result));
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateCompanyDto dto)
    {
        var employerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _companyService.UpdateCompanyAsync(employerId, dto);
        return Ok(ApiResponse<string>.Ok("Success"));
    }
}