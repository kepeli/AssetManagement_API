using Asset_Management_Application.Models.DTOs.AssetDto;

namespace Asset_Management_Application.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = false);
        Task SendBulkUploadResultAsync(string toEmail, BulkUploadResponse result, string fileName);
    }
}
