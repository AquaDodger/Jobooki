namespace Jobooki.Application.DTOs.Auth;

public record RefreshTokenResponseDto(
    string AccessToken,
    string RefreshToken
);