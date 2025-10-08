using System.Net;

namespace Asset_Management_Application.Models.DTOs.AssetDto
{
    public class Response<T>
    {
        public T? Data { get; set; }
        public bool Success { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        public HttpStatusCode StatusCode { get; set; }
    }
}
