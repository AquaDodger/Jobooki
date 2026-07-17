namespace Jobooki.Application.DTOs.Auth;

public record LoginDto(
    string UserNameOrEmail,
    string Password
);