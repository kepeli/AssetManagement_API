using Asset_Management_Application.Interfaces;
using Asset_Management_Application.Models.Domains.EmailModel;
using Asset_Management_Application.Models.DTOs.AssetDto;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace Asset_Management_Application.Services.EmailService
{
    public class EmailService: IEmailService
    {
        private EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = false)
        {
            try
            {
                using (var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort))
                {
                    client.Credentials = new NetworkCredential(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);
                    client.EnableSsl = _emailSettings.EnableSsl;

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromName),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = isHtml
                    };

                    mailMessage.To.Add(toEmail);

                    await client.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                // Log email sending errors
                Console.WriteLine($"Email sending failed: {ex.Message}");
                throw;
            }
        }
        public async Task SendBulkUploadResultAsync(string toEmail, BulkUploadResponse result, string fileName)
        {
            var subject = $"Bulk Upload Result - {fileName}";

            var body = $@"
            <h3>Bulk Upload Processing Result</h3>
            <p><strong>File:</strong> {fileName}</p>
            <p><strong>Status:</strong> {(result.Success ? "✅ Success" : "⚠️ Completed with errors")}</p>
            <p><strong>Total Records:</strong> {result.TotalRecords}</p>
            <p><strong>Successful:</strong> {result.SuccessfulRecords}</p>
            <p><strong>Failed:</strong> {result.FailedRecords}</p>
            
            {(result.Errors.Any() ? $@"
            <h4>Errors:</h4>
            <ul>
                {string.Join("", result.Errors.Take(10).Select(error => $"<li>{error}</li>"))}
            </ul>
            {(result.Errors.Count > 10 ? "<p>... and more errors</p>" : "")}
            " : "")}
            
            <br/>
            <p><em>This is an automated message from Asset Management System</em></p>
        ";

            await SendEmailAsync(toEmail, subject, body, true);
        }
    }
}
