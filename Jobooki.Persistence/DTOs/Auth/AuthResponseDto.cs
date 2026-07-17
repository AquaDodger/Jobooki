namespace Jobooki.Application.DTOs.Auth;

public record AuthResponseDto(
    bool IsSuccess,
    string? Token,
    string Message
);