using Jobooki.Application.DTOs.Auth;
using Jobooki.Application.Interfaces;
using Jobooki.Domain.Constants;
using Jobooki.Domain.Entities;
using Jobooki.Persistence.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Jobooki.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly IJwtService _jwtService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public AuthService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IJwtService jwtService,
        IRefreshTokenRepository refreshTokenRepository)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _jwtService = jwtService;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<AuthResponseDto> RegisterJobSeekerAsync(RegisterJobSeekerDto dto)
    {
        if (await _userManager.FindByEmailAsync(dto.Email) is not null)
            throw new Exception("Email already exists.");

        var user = new User(
            dto.FirstName,
            dto.LastName,
            dto.Email,
            dto.PhoneNumber,
            DateOnly.FromDateTime(dto.BirthDate));

        user.UserName = dto.UserName;
        if (dto.ProvinceId != Guid.Empty)
            user.ProvinceId = dto.ProvinceId;
        if (dto.CityId != Guid.Empty)
            user.CityId = dto.CityId;
        user.IsApproved = true;

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            throw new Exception(result.Errors.First().Description);

        await _userManager.AddToRoleAsync(user, AppRoles.JobSeeker);
        var accessToken = await _jwtService.GenerateTokenAsync(user);

        var refreshToken = await CreateRefreshTokenAsync(user);

        return new AuthResponseDto(
            true,
            accessToken,
            refreshToken,
            "Registration successful.");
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
            dto.PhoneNumber,
            DateOnly.FromDateTime(dto.BirthDate));

        user.UserName = dto.UserName;
        if (dto.ProvinceId != Guid.Empty)
            user.ProvinceId = dto.ProvinceId;
        if (dto.CityId != Guid.Empty)
            user.CityId = dto.CityId;
        user.Company = company;
        user.IsApproved = false;

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            throw new Exception(result.Errors.First().Description);

        await _userManager.AddToRoleAsync(user, AppRoles.Employer);
        var accessToken = await _jwtService.GenerateTokenAsync(user);

        var refreshToken = await CreateRefreshTokenAsync(user);

        return new AuthResponseDto(
            true,
            accessToken,
            refreshToken,
            "Employer registered successfully. Waiting for admin approval.");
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

        var accessToken = await _jwtService.GenerateTokenAsync(user);

        var refreshToken = await CreateRefreshTokenAsync(user);

        return new AuthResponseDto(
            true,
            accessToken,
            refreshToken,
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
    
    private async Task<string> CreateRefreshTokenAsync(User user)
    {
        var token = Guid.NewGuid().ToString("N") +
                    Guid.NewGuid().ToString("N");

        await _refreshTokenRepository.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        });

        await _refreshTokenRepository.SaveChangesAsync();

        return token;
    }
    
    public async Task<AuthResponseDto> RefreshAsync(string refreshToken)
    {
        var token = await _refreshTokenRepository.GetByTokenAsync(refreshToken);

        if (token is null)
            throw new UnauthorizedAccessException("Invalid refresh token.");

        if (token.IsRevoked)
            throw new UnauthorizedAccessException("Refresh token revoked.");

        if (token.ExpiresAt < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Refresh token expired.");

        var accessToken =
            await _jwtService.GenerateTokenAsync(token.User);

        token.IsRevoked = true;

        await _refreshTokenRepository.SaveChangesAsync();

        var newRefresh =
            await CreateRefreshTokenAsync(token.User);

        return new AuthResponseDto(
            true,
            accessToken,
            newRefresh,
            "Token refreshed successfully.");
    }
    
    public async Task LogoutAsync(string refreshToken)
    {
        var token = await _refreshTokenRepository.GetByTokenAsync(refreshToken);

        if (token is null)
            return;

        token.IsRevoked = true;

        await _refreshTokenRepository.SaveChangesAsync();
    }
}