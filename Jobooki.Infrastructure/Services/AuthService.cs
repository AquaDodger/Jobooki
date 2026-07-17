using Jobooki.Application.DTOs.Auth;
using Jobooki.Application.Interfaces;
using Jobooki.Domain.Constants;
using Jobooki.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Jobooki.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly IJwtService _jwtService;

    public AuthService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IJwtService jwtService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> RegisterCandidateAsync(RegisterJobSeekerDto dto)
    {
        if (await _userManager.FindByEmailAsync(dto.Email) is not null)
            throw new Exception("Email already exists.");

        var user = new User(dto.FirstName, dto.LastName, dto.Email, dto.PhoneNumber);
        user.BirthDate = DateOnly.FromDateTime(dto.BirthDate);
        user.ProvinceId = dto.ProvinceId;
        user.CityId = dto.CityId;
        user.IsApproved = true;

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            throw new Exception(result.Errors.First().Description);

        await _userManager.AddToRoleAsync(user, AppRoles.JobSeeker);
        var token = await _jwtService.GenerateTokenAsync(user);

        return new AuthResponseDto(true, token, "Registration successful.");
    }

    public async Task<AuthResponseDto> RegisterEmployerAsync(RegisterEmployerDto dto)
    {
        if (await _userManager.FindByEmailAsync(dto.Email) is not null)
            throw new Exception("Email already exists.");

        var company = new Company(
            dto.CompanyName,
            dto.CompanyDescription);
        company.PhoneNumber = dto.CompanyPhoneNumber;
        company.Website = dto.Website;
        var user = new User(
            dto.FirstName,
            dto.LastName,
            dto.Email,
            dto.PhoneNumber);

        user.BirthDate = DateOnly.FromDateTime(dto.BirthDate);
        user.ProvinceId = dto.ProvinceId;
        user.CityId = dto.CityId;
        user.Company = company;
        user.IsApproved = false;

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            throw new Exception(result.Errors.First().Description);

        await _userManager.AddToRoleAsync(user, AppRoles.Employer);
        var token = await _jwtService.GenerateTokenAsync(user);
        
        return new AuthResponseDto(true, token, "Employer registered successfully. Waiting for admin approval.");
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user =
            await _userManager.FindByEmailAsync(dto.UserNameOrEmail)
            ?? await _userManager.FindByNameAsync(dto.UserNameOrEmail);
        if (user is null)
            throw new Exception("Invalid username or password.");

        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        if (!result.Succeeded)
            throw new Exception("Invalid username or password.");

        var token = await _jwtService.GenerateTokenAsync(user);
        return new AuthResponseDto(
            true,
            token,
            "Login successful.");
    }

    public async Task ApproveEmployerAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            throw new Exception("User not found.");
        user.IsApproved = true;
        await _userManager.UpdateAsync(user);
    }
}