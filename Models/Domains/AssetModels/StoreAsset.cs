namespace Asset_Management_Application.Models.Domains.AssetModels
{
    public class StoreAsset
    {
        public Guid Id { get; set; }
        public string TagId { get; set; }
        public string ItemBrandName { get; set; }
        public string Model { get; set; }
        public string SerialNo { get; set; }
        public string ModelNo { get; set; }
        public string AssetCondition { get; set; }
        public bool IsITApprove { get; set; }
        public DateTime IsITAprroveDate { get; set; }
        public bool IsInternalControlApproved { get; set; }
        public DateTime IsInternalControlApproveDate { get; set; } 
        public DateTime AssetCreatedAt { get; set; }
        public bool isAssigned { get; set; }
    }
}
