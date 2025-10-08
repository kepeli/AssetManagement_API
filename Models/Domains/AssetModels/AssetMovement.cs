using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Asset_Management_Application.Models.Domains.AssetModels
{
    public class AssetMovement
    {
        public Guid Id { get; set; }
        public string ModelNo { get; set; }
        public string SystemName { get; set; }
        public string InitiatorId { get; set; }
        public DateTime DateOfInitaition { get; set; }
        public DateTime? DateOfApprover { get; set; }
        public bool isApproved { get; set; }
        public string? WithdrawalReason { get; set; }
        public string? DisapprovalReason { get; set; }
        public bool AssetMovementStatus { get; set; }
        public string AssetCondition { get; set; }


        //Navigation Property
        public User User { get; set; }
        public StoreAsset storeAssetSerialNumber { get; set; }

    }
}
