using Asset_Management_Application.Models.Domains.AssetModels;
using Asset_Management_Application.Models.DTOs.AssetDto;
//using Azure;

namespace Asset_Management_Application.Interfaces
{
    public interface IAssetService
    {
        Task<Response<StoreAsset>> CreateAsync(StoreAssetDTO addAssetDTO);
        Task<Response<List<AssetDTO>>> GetAllAsync();
        Task<Response<AssetDTO>> GetByIdAsync(string id);
        Task<BulkUploadResponse> BulkUploadAssetsAsync(IFormFile file);
        Task<Response<AssetMovement>> AssignAssetAsync(AssignAssetDTO assignAssetDTO);

        Task<Response<StoreAsset>> ITApporveAssetAsync(string serialNumber);

        Task<Response<List<AssetDTO>>> PendingITApprovalAsync();
        Task<Response<List<AssetDTO>>> PendingInternalControlApprovalAsync();
    }
}
