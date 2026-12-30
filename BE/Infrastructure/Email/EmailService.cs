using Application.Dtos.Email;
using Application.Interfaces.Email;
using Domain.Constants;
using Domain.Helpers;
using Domain.Messages;
using MailKit.Net.Smtp;
using MailKit.Security;
using MailKit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace Infrastructure.Email;

public class EmailService(
    ILogger<EmailService> logger,
    IConfiguration configuration) : IEmailService
{
    public async Task<string> SendEmail(SendEmailReqDto request)
    {
        if (request.ToEmails.Count < 1 || request.ToEmails.Any(email => !email.IsValidEmail()))
        {
            logger.LogError("Send email failed: invalid To address ({Count} recipients)", request.ToEmails.Count);
            return EmailControllerMsg.Create.ValidateToEmailFailed;
        }

        if (request.CcEmails != null && request.CcEmails.Any(email => !email.IsValidEmail()))
        {
            logger.LogError("Send email failed: invalid Cc address");
            return EmailControllerMsg.Create.ValidateCcEmailFailed;
        }

        if (request.BccEmails != null && request.BccEmails.Any(email => !email.IsValidEmail()))
        {
            logger.LogError("Send email failed: invalid Bcc address");
            return EmailControllerMsg.Create.ValidateBccEmailFailed;
        }

        var (smtpConfig, isValid) = LoadSmtpConfig();
        if (smtpConfig == null || !isValid) return EmailControllerMsg.Create.ConfigurationLoadFailed;

        try
        {
            var body = await BindingDataToTemplate(request.TemplatePath, request.DataBinding);

            using var client = new SmtpClient();
            var socketOptions = smtpConfig.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None;
            await client.ConnectAsync(smtpConfig.Host, smtpConfig.Port, socketOptions);

            // Mailpit (development) accepts mail without credentials.
            if (!string.IsNullOrWhiteSpace(smtpConfig.Username))
            {
                await client.AuthenticateAsync(smtpConfig.Username, smtpConfig.Password);
            }

            foreach (var toEmails in request.ToEmails.Chunk(GlobalConstants.MaxBatchSize.MaxBatch100))
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(configuration[ConfigKeys.Smtp.FromName] ?? string.Empty, smtpConfig.From));
                message.To.AddRange(toEmails.Select(MailboxAddress.Parse));
                request.CcEmails?.ForEach(cc => message.Cc.Add(MailboxAddress.Parse(cc)));
                request.BccEmails?.ForEach(bcc => message.Bcc.Add(MailboxAddress.Parse(bcc)));
                message.Subject = request.Subject;
                message.Body = new BodyBuilder { HtmlBody = body }.ToMessageBody();

                // MailKit 5: a message is sent through a SendRequest.
                await client.SendAsync(new SendRequest(message));
                logger.LogInformation("Email \"{Subject}\" sent to {Count} recipients", request.Subject, toEmails.Length);
            }

            await client.DisconnectAsync(true);
            return string.Empty;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Send email failed");
            return EmailControllerMsg.Create.Exception;
        }
    }

    private static async Task<string> BindingDataToTemplate(string templatePath, Dictionary<string, string>? dataBinding)
    {
        var bodyContent = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, templatePath));

        if (dataBinding != null)
        {
            foreach (var item in dataBinding)
            {
                bodyContent = bodyContent.Replace(item.Key, item.Value);
            }
        }

        return bodyContent;
    }

    private (SmtpConfig?, bool) LoadSmtpConfig()
    {
        var smtpFromEmail = configuration.GetSection(ConfigKeys.Smtp.From).Value;
        var smtpHost = configuration.GetSection(ConfigKeys.Smtp.Host).Value;
        var smtpPort = configuration.GetSection(ConfigKeys.Smtp.Port).Get<int?>();

        if (string.IsNullOrWhiteSpace(smtpFromEmail)
            || string.IsNullOrWhiteSpace(smtpHost)
            || smtpPort == null)
        {
            logger.LogWarning("Email not sent: {Host}, {Port} and {From} must be configured",
                ConfigKeys.Smtp.Host, ConfigKeys.Smtp.Port, ConfigKeys.Smtp.From);
            return (null, false);
        }

        var result = new SmtpConfig
        {
            From = smtpFromEmail,
            Username = configuration.GetSection(ConfigKeys.Smtp.Username).Value ?? string.Empty,
            Host = smtpHost,
            Port = smtpPort.Value,
            Password = configuration.GetSection(ConfigKeys.Smtp.Password).Value ?? string.Empty,
            EnableSsl = configuration.GetSection(ConfigKeys.Smtp.EnableSsl).Get<bool?>() ?? true
        };

        return (result, true);
    }
}
