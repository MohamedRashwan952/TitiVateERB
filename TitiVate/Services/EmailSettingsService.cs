using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using TitiVat.Data;
using TitiVat.Models;
using System.Threading.Tasks;

public interface IEmailService
{
    Task<EmailSendResult> SendEmailAsync(EmailMessage message);
    Task LogEmailAsync(WEmailLog log);
    Task<string> GetTemplateAsync(string templateName);
}

public interface IEmailSettingsService
{
    Task<EmailSettings> GetEmailSettingsAsync();
}

public class EmailSettingsService : IEmailSettingsService
{
    private readonly TitiVateContext _context;

    public EmailSettingsService(TitiVateContext context)
    {
        _context = context;
    }

    public async Task<EmailSettings> GetEmailSettingsAsync()
    {
        var settings = await _context.WSysEmail
            .Where(s => s.SettingType == "Email")
            .ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue);

        return new EmailSettings
        {
            SmtpServer = settings.GetValueOrDefault("SmtpServer"),
            Port = int.Parse(settings.GetValueOrDefault("Port", "587")),
            Username = settings.GetValueOrDefault("Username"),
            Password = settings.GetValueOrDefault("Password"),
            FromName = settings.GetValueOrDefault("FromName"),
            FromAddress = settings.GetValueOrDefault("FromAddress"),
            EnableSSL = bool.Parse(settings.GetValueOrDefault("EnableSSL", "true")),
            Timeout = int.Parse(settings.GetValueOrDefault("Timeout", "10000"))
        };
    }
}

public class EmailService : IEmailService
{
    private readonly TitiVateContext _context;
    private readonly ILogger<EmailService> _logger;
    private readonly IEmailSettingsService _emailSettingsService;

    public EmailService(TitiVateContext context,
                      ILogger<EmailService> logger,
                      IEmailSettingsService emailSettingsService)
    {
        _context = context;
        _logger = logger;
        _emailSettingsService = emailSettingsService;
    }

    public async Task<EmailSendResult> SendEmailAsync(EmailMessage message)
    {
        try
        {
            // Get settings from the service
            var settings = await _emailSettingsService.GetEmailSettingsAsync();

            // التحقق من وجود الإعدادات
            if (string.IsNullOrEmpty(settings.SmtpServer))
            {
                _logger.LogError("SMTP server is not configured");
                return new EmailSendResult
                {
                    Success = false,
                    ErrorMessage = "SMTP server is not configured"
                };
            }

            var mimeMessage = new MimeMessage();
            mimeMessage.From.Add(new MailboxAddress(settings.FromName, settings.FromAddress));

            foreach (var recipient in message.To)
            {
                mimeMessage.To.Add(new MailboxAddress(recipient.Name, recipient.Address));
            }

            mimeMessage.Subject = message.Subject;

            var builder = new BodyBuilder { HtmlBody = message.Body };

            // إضافة المرفقات إذا وجدت
            foreach (var attachment in message.Attachments)
            {
                builder.Attachments.Add(attachment.FileName, attachment.Content);
            }

            mimeMessage.Body = builder.ToMessageBody();

            using var client = new SmtpClient();

            // الاتصال بخادم SMTP
            await client.ConnectAsync(settings.SmtpServer, settings.Port, SecureSocketOptions.StartTls);

            // المصادقة إذا كانت مطلوبة
            if (!string.IsNullOrEmpty(settings.Username) && !string.IsNullOrEmpty(settings.Password))
            {
                await client.AuthenticateAsync(settings.Username, settings.Password);
            }

            await client.SendAsync(mimeMessage);
            await client.DisconnectAsync(true);

            _logger.LogInformation("Email sent successfully to {Recipient}", message.To[0].Address);

            return new EmailSendResult { Success = true };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending email to {Recipient}", message.To[0]?.Address);
            return new EmailSendResult
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task LogEmailAsync(WEmailLog log)
    {
        try
        {
            _context.WEmailLog.Add(log);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging email");
        }
    }

    public async Task<string> GetTemplateAsync(string templateName)
    {
        try
        {
            var template = await _context.WEmailTemp
                .FirstOrDefaultAsync(t => t.TemplateName == templateName && t.IsActive);

            return template?.Body ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting email template");
            return string.Empty;
        }
    }
}