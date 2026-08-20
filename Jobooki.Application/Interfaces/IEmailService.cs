namespace Jobooki.Domain.Settings;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string body);
}