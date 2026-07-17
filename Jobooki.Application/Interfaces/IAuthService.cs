using Jobooki.Application.DTOs.Auth;

namespace Jobooki.Application.Interfaces;

public interface IAuthService
{
    public Task<AuthResponseDto> RegisterCandidateAsync(RegisterJobSeekerDto dto);
    public Task<AuthResponseDto> RegisterEmployerAsync(RegisterEmployerDto dto);
    public Task<AuthResponseDto> LoginAsync(LoginDto dto);
    public Task ApproveEmployerAsync(Guid userId);
}