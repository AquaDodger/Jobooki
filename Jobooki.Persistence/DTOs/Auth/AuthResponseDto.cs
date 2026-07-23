namespace Jobooki.Application.DTOs.Auth;

public record AuthResponseDto(
    bool IsSuccess,
    string? AccessToken,
    string? RefreshToken,
    string Message
);