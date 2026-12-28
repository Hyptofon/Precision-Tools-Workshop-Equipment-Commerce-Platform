namespace Torq.Application.Common.Interfaces;

/// <summary>Delivers transactional emails via SMTP (Mailpit in dev/QA).</summary>
public interface IEmailSender
{
    /// <summary>Sends an email with both HTML and plain-text bodies.</summary>
    Task SendAsync(string toEmail, string subject, string htmlBody, string textBody, CancellationToken cancellationToken = default);
}
