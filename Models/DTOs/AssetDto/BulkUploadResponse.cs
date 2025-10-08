namespace Asset_Management_Application.Models.DTOs.AssetDto
{
    public class BulkUploadResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int TotalRecords { get; set; }
        public int SuccessfulRecords { get; set; }
        public int FailedRecords { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
