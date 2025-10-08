namespace Asset_Management_Application.Models.DTOs.AssetDto
{
    public class ApproveAssetDTO
    {
        public bool IsITApprove { get; set; }
        public DateTime IsITAprroveDate { get; set; }
        public bool IsInternalControlApproved { get; set; }
        public DateTime IsInternalControlApproveDate { get; set; }
    }
}
