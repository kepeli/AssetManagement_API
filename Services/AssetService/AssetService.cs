using Asset_Management_Application.Data;
using Asset_Management_Application.Interfaces;
using Asset_Management_Application.Models.Domains.AssetModels;
using Asset_Management_Application.Models.DTOs.AssetDto;
using Asset_Management_Application.Services.Staff;



//using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Asset_Management_Application.Services.AssetService
{
    public class AssetService: IAssetService
    {
        private readonly AssetManagementDbContext _dbContext;
        private readonly IEmailService _emailService;
        private readonly IStaffService _staffService;

        public AssetService(AssetManagementDbContext dbContext, IEmailService emailService, IStaffService staffService)
        { 
            _dbContext = dbContext;
            _emailService = emailService;
            _staffService = staffService;
        }


        public async Task<Response<StoreAsset>> CreateAsync(StoreAssetDTO storeAssetDTO)
        {
            var existingAsset = await _dbContext.StoreAssets.FirstOrDefaultAsync(x => x.SerialNo == storeAssetDTO.SerialNo);

            if (existingAsset != null) 
            {
                return new Response<StoreAsset>
                {
                    Message = "Asset with this serial number already exists",
                    Success = false,
                    Data = null,
                    StatusCode = System.Net.HttpStatusCode.BadRequest
                };
            }


            var newAsset = new StoreAsset
            {
                TagId = storeAssetDTO.TagId,
                ItemBrandName = storeAssetDTO.ItemBrandName,
                Model = storeAssetDTO.Model,
                ModelNo = storeAssetDTO.ModelNo,
                SerialNo = storeAssetDTO.SerialNo,
                AssetCondition = storeAssetDTO.AssetCondition,
                AssetCreatedAt = DateTime.Now
            };

            await _dbContext.StoreAssets.AddAsync(newAsset);
            await _dbContext.SaveChangesAsync();

            return new Response<StoreAsset>
            {
                Message = "Asset created successfully",
                Success = true,
                Data = newAsset,
                StatusCode = System.Net.HttpStatusCode.Created
            };
        }

        public async Task<Response<List<AssetDTO>>> GetAllAsync()
        {
            var existingAssets = await _dbContext.StoreAssets.Where(x => 
            x.IsITApprove == true && 
            x.IsInternalControlApproved == true).ToListAsync();

            var assetsDto = new List<AssetDTO>();
            foreach (var existingAsset in existingAssets) 
            {
                assetsDto.Add(new AssetDTO()
                {
                    Id = existingAsset.Id,
                    TagId = existingAsset.TagId,
                    ItemBrandName = existingAsset.ItemBrandName,
                    Model = existingAsset.Model,
                    SerialNo = existingAsset.SerialNo,
                    ModelNo = existingAsset.ModelNo,
                    AssetCondition = existingAsset.AssetCondition,
                    CreatedAt = existingAsset.AssetCreatedAt

                });
            }

            return new Response<List<AssetDTO>>
            {
                Message = "List of all Assets",
                Success = true,
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = assetsDto
            };
        }

        public async Task<Response<AssetDTO>> GetByIdAsync(string id)
        {
            var existingAsset = await _dbContext.StoreAssets.FirstOrDefaultAsync(x => x.SerialNo == id);
            if (existingAsset == null)
            {
                return new Response<AssetDTO>
                {
                    Message = "Asset not found",
                    Success = false,
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Data = null
                };
            }

            var assetDto = new AssetDTO
            {
                Id = existingAsset.Id,
                TagId = existingAsset.TagId,
                ItemBrandName = existingAsset.ItemBrandName,
                Model = existingAsset.Model,
                SerialNo = existingAsset.SerialNo,
                ModelNo = existingAsset.ModelNo,
                AssetCondition = existingAsset.AssetCondition,
                CreatedAt = existingAsset.AssetCreatedAt
            };

            return new Response<AssetDTO>
            {
                Message = "Asset exist",
                Success = true,
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = assetDto
            };


        }


        public async Task<BulkUploadResponse> BulkUploadAssetsAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return new BulkUploadResponse
                {
                    Success = false,
                    Message = "No file uploaded",
                    TotalRecords = 0,
                    SuccessfulRecords = 0,
                    FailedRecords = 0,

                };
            }


            var response = new BulkUploadResponse();
            var assetsToAdd = new List<StoreAsset>();
            var errors = new List<string>();

            int rowNumber = 0;

            try
            {
                using (var reader = new StreamReader(file.OpenReadStream()))
                {

                    while (!reader.EndOfStream)
                    {
                        rowNumber++;
                        var line = await reader.ReadLineAsync();

                        // Skip header row
                        if (rowNumber == 1) continue;

                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        try
                        {
                            var values = ParseCsvLine(line);

                            if (values.Length < 6)
                            {
                                errors.Add($"Row {rowNumber}: Invalid data - insufficient columns");
                                continue;
                            }

                            var assetDto = new AssetDTO
                            {
                                TagId = values[0].Trim(),
                                ItemBrandName = values[1].Trim(),
                                Model = values[2].Trim(),
                                SerialNo = values[3].Trim(),
                                ModelNo = values[4].Trim(),
                                AssetCondition = values[5].Trim()
                            };

                            // Validate asset
                            var validationResult = ValidateAsset(assetDto);
                            if (!validationResult.IsValid)
                            {
                                errors.Add($"Row {rowNumber}: {validationResult.ErrorMessage}");
                                continue;
                            }

                            // Check for duplicate serial number
                            var existingAsset = await _dbContext.StoreAssets
                                .FirstOrDefaultAsync(a => a.SerialNo == assetDto.SerialNo);

                            if (existingAsset != null)
                            {
                                errors.Add($"Row {rowNumber}: Serial number {assetDto.SerialNo} already exists");
                                continue;
                            }

                            var asset = new StoreAsset
                            {
                                TagId = assetDto.TagId,
                                ItemBrandName = assetDto.ItemBrandName,
                                Model = assetDto.Model,
                                SerialNo = assetDto.SerialNo,
                                ModelNo = assetDto.ModelNo,
                                AssetCondition = assetDto.AssetCondition,
                                AssetCreatedAt = DateTime.UtcNow
                            };

                            assetsToAdd.Add(asset);
                        }
                        catch (Exception ex)
                        {
                            errors.Add($"Row {rowNumber}: Error processing record - {ex.Message}");
                        }
                    }
                }

                if (assetsToAdd.Any())
                {
                    await _dbContext.StoreAssets.AddRangeAsync(assetsToAdd);
                    await _dbContext.SaveChangesAsync();
                }

                if (assetsToAdd.Any())
                {
                    await _dbContext.StoreAssets.AddRangeAsync(assetsToAdd);
                    await _dbContext.SaveChangesAsync();
                }

                response.TotalRecords = rowNumber - 1; // Exclude header
                response.SuccessfulRecords = assetsToAdd.Count;
                response.FailedRecords = errors.Count;
                response.Errors = errors;
                response.Success = errors.Count == 0;
                response.Message = errors.Count == 0
                    ? "All assets uploaded successfully"
                    : $"{assetsToAdd.Count} assets uploaded, {errors.Count} failed";

                return response;

            } catch (Exception ex) 
            {
            response.Success = false;
            response.Message = $"Bulk upload failed: {ex.Message}";
            return response;

            }
        }

        private string[] ParseCsvLine(string line)
        {
            var values = new List<string>();
            var current = new StringBuilder();
            var inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    values.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            values.Add(current.ToString());
            return values.ToArray();
        }

        private (bool IsValid, string ErrorMessage) ValidateAsset(AssetDTO asset)
        {
            if (string.IsNullOrEmpty(asset.SerialNo))
                return (false, "Serial number is required");

            if (string.IsNullOrEmpty(asset.TagId))
                return (false, "Tag ID is required");

            if (string.IsNullOrEmpty(asset.AssetCondition))
                return (false, "Status is required");

            return (true, string.Empty);
        }


        public async Task<Response<AssetMovement>> AssignAssetAsync(AssignAssetDTO assignAssetDTO)
        {
            var email = _staffService.GetCurrentUserName();
            //var staffId = _staffService.GetCurrentUserId();

            var assetSerialN0 = await _dbContext.StoreAssets.FirstOrDefaultAsync(x => x.SerialNo == assignAssetDTO.SerialNo);

            if (assetSerialN0 != null)
            {  
                var assetMovement = new AssetMovement
                {
                    ModelNo = assignAssetDTO.ModelNo,
                    SystemName = assignAssetDTO.SystemName,
                    AssetCondition = assignAssetDTO.AssetCondition,
                    DateOfInitaition = DateTime.Now,
                    InitiatorId = "",
                    storeAssetSerialNumber = assetSerialN0
                };
            }

            return new Response<AssetMovement>
            {
                Message = "Asset does not exist in the store",
                Success = false,
                Data = null,
                StatusCode = System.Net.HttpStatusCode.BadRequest
            };


        }

        public async Task<Response<StoreAsset>> ITApporveAssetAsync(string serialNumber)
        {
            var existingAsset = await _dbContext.StoreAssets.FirstOrDefaultAsync(x => x.SerialNo == serialNumber);
            
            if (existingAsset != null) 
            {
                return new Response<StoreAsset>
                {
                    Message = "no asset found",
                    Success = false,
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Data = null
                };
            }

            existingAsset.IsITApprove = true;
            existingAsset.IsITAprroveDate = DateTime.Now;

            await _dbContext.SaveChangesAsync();
            return new Response<StoreAsset>
            {
                Message = $"IT Asset with serial number {serialNumber} has been approved",
                Success = true,
                StatusCode = System.Net.HttpStatusCode.Created,
                Data = null
            };
        }

        public async Task<Response<List<AssetDTO>>> PendingITApprovalAsync()
        {
            var existingAssets = await _dbContext.StoreAssets.Where(x => 
            x.IsITApprove == false && 
            x.IsInternalControlApproved == false).ToListAsync();


            var assetsDto = new List<AssetDTO>();
            foreach (var existingAsset in existingAssets)
            {
                assetsDto.Add(new AssetDTO()
                {
                    Id = existingAsset.Id,
                    TagId = existingAsset.TagId,
                    ItemBrandName = existingAsset.ItemBrandName,
                    Model = existingAsset.Model,
                    SerialNo = existingAsset.SerialNo,
                    ModelNo = existingAsset.ModelNo,
                    AssetCondition = existingAsset.AssetCondition,
                    CreatedAt = existingAsset.AssetCreatedAt

                });
            }

            return new Response<List<AssetDTO>>
            {
                Message = "List of all Assets pensing IT Approval",
                Success = true,
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = assetsDto
            };


        }

        public async Task<Response<List<AssetDTO>>> PendingInternalControlApprovalAsync()
        {
            var existingAssets = await _dbContext.StoreAssets.Where(x => 
            x.IsITApprove == true &&
            x.IsInternalControlApproved == false).ToListAsync();

            var assetsDto = new List<AssetDTO>();
            foreach (var existingAsset in existingAssets)
            {
                assetsDto.Add(new AssetDTO()
                {
                    Id = existingAsset.Id,
                    TagId = existingAsset.TagId,
                    Model = existingAsset.Model,
                    SerialNo= existingAsset.SerialNo,
                    ModelNo = existingAsset.ModelNo,
                    AssetCondition = existingAsset.AssetCondition,
                    CreatedAt = existingAsset.AssetCreatedAt
                });
            }

            return new Response<List<AssetDTO>>
            {
                Message = "List of all Assets pending Internal Control Approval",
                Success = true,
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = assetsDto
            };
        }
    }

}


