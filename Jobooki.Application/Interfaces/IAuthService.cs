using Jobooki.Application.DTOs.Auth;

namespace Jobooki.Application.Interfaces;

public interface IAuthService
{
    public Task<AuthResponseDto> RegisterJobSeekerAsync(RegisterJobSeekerDto dto);
    public Task<AuthResponseDto> RegisterEmployerAsync(RegisterEmployerDto dto);
    public Task<AuthResponseDto> LoginAsync(LoginDto dto);
    public Task ApproveEmployerAsync(Guid userId);
    Task<AuthResponseDto> RefreshAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
}