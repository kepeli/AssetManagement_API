using System.ComponentModel.DataAnnotations;

namespace Asset_Management_Application.Models.DTOs.AssetDto
{
    public class StoreAssetDTO
    {
        public string? TagId { get; set; }
        [Required]
        public string ItemBrandName { get; set; }
        [Required]
        public string Model { get; set; }
        [Required]
        public string ModelNo { get; set; }
        [Required]
        public string SerialNo { get; set; }
        [Required]
        public string AssetCondition { get; set; }
    }
}
