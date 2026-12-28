using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using Torq.Application.Common.Interfaces;

namespace Torq.Infrastructure.Notifications;

/// <summary>SMTP email sender using MailKit (targets Mailpit in Dev/QA).</summary>
public sealed class MailKitEmailSender(IConfiguration configuration) : IEmailSender
{
    public async Task SendAsync(
        string toEmail,
        string subject,
        string htmlBody,
        string textBody,
        CancellationToken cancellationToken = default)
    {
        var host = configuration["Mail:SmtpHost"] ?? "localhost";
        var port = configuration.GetValue("Mail:SmtpPort", 1025);
        var from = configuration["Mail:From"] ?? "no-reply@torq.dev";

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("TORQ Commerce", from));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = new BodyBuilder
        {
            HtmlBody = htmlBody,
            TextBody = textBody
        }.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, SecureSocketOptions.None, cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}
