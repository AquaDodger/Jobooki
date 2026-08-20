using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Jobooki.Api.Configs;
using Jobooki.Domain.Constants;
using Jobooki.Domain.Entities;
using Jobooki.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Jobooki.Infrastructure.Security;

public class JwtService : IJwtService
{
    private readonly JwtSettings _settings;
    private readonly UserManager<User> _userManager;

    public JwtService(
        IOptions<JwtSettings> options,
        UserManager<User> userManager)
    {
        _settings = options.Value;
        _userManager = userManager;
    }

    public async Task<string> GenerateTokenAsync(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(ClaimTypes.Name, user.UserName!),
            new(AppClaims.IsApproved, user.IsApproved.ToString())
        };
        
        var roles = await _userManager.GetRolesAsync(user);

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_settings.Secret));

        var credential = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.ExpiresInMinutes),
            signingCredentials: credential);
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    
}