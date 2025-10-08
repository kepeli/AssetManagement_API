using System.ComponentModel.DataAnnotations;

namespace Asset_Management_Application.Models.DTOs.AssetDto
{
    public class AssetDTO
    {
        public Guid Id { get; set; }
        public string TagId { get; set; }
        public string ItemBrandName { get; set; }
        public string Model { get; set; }
        public string SerialNo { get; set; }
        public string ModelNo { get; set; }
        public string AssetCondition { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
