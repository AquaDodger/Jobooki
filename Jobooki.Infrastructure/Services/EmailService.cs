using System.Net;
using System.Net.Mail;
using Jobooki.Domain.Settings;
using Microsoft.Extensions.Options;

namespace Jobooki.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> options)
    {
        _settings = options.Value;
    }

    public async Task SendAsync(string to, string subject, string body)
    {
        using var client = new SmtpClient(_settings.Host, _settings.Port);

        client.EnableSsl = true;
        client.Credentials = new NetworkCredential(_settings.Email, _settings.Password);

        using var message = new MailMessage();
        message.From = new MailAddress(_settings.Email, _settings.DisplayName);

        message.To.Add(to);
        message.Subject = subject;
        message.Body = body;
        message.IsBodyHtml = true;

        await client.SendMailAsync(message);
    }
}