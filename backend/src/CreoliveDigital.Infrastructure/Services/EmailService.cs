using CreoliveDigital.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CreoliveDigital.Infrastructure.Services;

/// <summary>
/// Email service using SMTP. In development, logs to console.
/// Configure via appsettings: Smtp:Host, Smtp:Port, Smtp:User, Smtp:Password, Smtp:From
/// </summary>
public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task SendAsync(string to, string subject, string htmlBody)
    {
        // Development mode: log the email
        var smtpHost = _config["Smtp:Host"];
        if (string.IsNullOrEmpty(smtpHost))
        {
            _logger.LogInformation("[Email Dev] To: {To} | Subject: {Subject}", to, subject);
            await Task.CompletedTask;
            return;
        }

        // Production: send via SMTP
        using var client = new System.Net.Mail.SmtpClient(smtpHost)
        {
            Port = int.Parse(_config["Smtp:Port"] ?? "587"),
            Credentials = new System.Net.NetworkCredential(
                _config["Smtp:User"], _config["Smtp:Password"]),
            EnableSsl = true,
        };

        var from = _config["Smtp:From"] ?? "noreply@creolive.digital";
        using var message = new System.Net.Mail.MailMessage(from, to, subject, htmlBody)
        {
            IsBodyHtml = true,
        };

        await client.SendMailAsync(message);
    }

    public async Task SendTemplateAsync(string to, string templateName, object templateData)
    {
        // Simple template rendering: replace {{Key}} placeholders with property values
        var templatePath = Path.Combine(AppContext.BaseDirectory, "EmailTemplates", $"{templateName}.html");
        string body;
        if (File.Exists(templatePath))
        {
            body = await File.ReadAllTextAsync(templatePath);
            foreach (var prop in templateData.GetType().GetProperties())
                body = body.Replace($"{{{{{prop.Name}}}}}", prop.GetValue(templateData)?.ToString() ?? "");
        }
        else
        {
            _logger.LogWarning("[Email] Template not found: {Template}", templateName);
            body = $"<p>Template '{templateName}' not found. Data: {System.Text.Json.JsonSerializer.Serialize(templateData)}</p>";
        }
        await SendAsync(to, templateName, body);
    }
}
