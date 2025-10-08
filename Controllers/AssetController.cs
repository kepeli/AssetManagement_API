using Asset_Management_Application.Data;
using Asset_Management_Application.Interfaces;
using Asset_Management_Application.Models.DTOs.AssetDto;
using Asset_Management_Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Asset_Management_Application.Controllers
{
    [Route("api/")]
    [ApiController]
    //[ApiKeyAuth]
    public class AssetController : ControllerBase
    {
        private readonly IAssetService _assetService;

        public AssetController(IAssetService assetService)
        {
            _assetService = assetService;
        }


        //GETT ALL ASSET


        //CREATE AN ASSET
        [Route("StoreAsset")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StoreAssetDTO storeAssetDTO)
        {
            var result = await _assetService.CreateAsync(storeAssetDTO);
            return result.StatusCode switch
            {
                HttpStatusCode.Created => CreatedAtAction(nameof(GetById), new { id = result.Data.Id }, result),
                HttpStatusCode.BadRequest => BadRequest(result),
                _ => StatusCode((int)result.StatusCode, result)
            };
        }

        [Route("GetAllAsset")]
        [HttpGet]
        //[Authorize]
        public async Task<IActionResult> GetAll()
        {
            var result = await _assetService.GetAllAsync();
            return result.StatusCode switch
            {
                HttpStatusCode.OK => Ok(result),
                HttpStatusCode.BadRequest => BadRequest(result),
                _ => StatusCode((int)result.StatusCode, result)
            };
        }

        [Route("GetAssetById/{id}")]
        [HttpGet]
        public async Task<IActionResult> GetById(string id)
        {
            var result = await _assetService.GetByIdAsync(id);
            return result.StatusCode switch
            {
                HttpStatusCode.OK => Ok(result),
                HttpStatusCode.BadRequest => BadRequest(result),
                _ => StatusCode((int)result.StatusCode, result)
            };
        }

        [Route("BulkUploadAsset")]
        [HttpPost]
        public async Task<IActionResult> BulkUpload(IFormFile file)
        {
            try
            {
                var result = await _assetService.BulkUploadAssetsAsync(file);

                if (result.Success)
                    return Ok(result);
                else
                    return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [Route("AssignAsset")]
        [HttpPost]
        public async Task<IActionResult> AssignAsset(AssignAssetDTO assignAssetDTO)
        {
            var result = await _assetService.AssignAssetAsync(assignAssetDTO);
            return result.StatusCode switch
            {
                HttpStatusCode.OK => Ok(result),
                HttpStatusCode.BadRequest => BadRequest(result),
                _ => StatusCode((int)result.StatusCode, result)
            };
        }

        [Route("ITApporveAsset")]
        [HttpPut]
        public async Task<IActionResult> ITApporveAsset(string serialNumber)
        {
            var result = await _assetService.ITApporveAssetAsync(serialNumber);
            return result.StatusCode switch
            {
                HttpStatusCode.OK => Ok(result),
                HttpStatusCode.BadRequest => BadRequest(result),
                _ => StatusCode((int)result.StatusCode, result)
            };
        }

        [Route("PendingITApproval")]
        [HttpGet]
        public async Task<IActionResult> PendingITApproval()
        {
            var result = await _assetService.PendingITApprovalAsync();
            return result.StatusCode switch
            {
                HttpStatusCode.OK => Ok(result),
                HttpStatusCode.BadRequest => BadRequest(result),
                _ => StatusCode((int)result.StatusCode, result)
            };
        }

        [Route("PendingInternalControlApproval")]
        [HttpGet]
        public async Task<IActionResult> PendingInternalControlApproval()
        {
            var result = await _assetService.PendingInternalControlApprovalAsync();
            return result.StatusCode switch
            {
                HttpStatusCode.OK => Ok(result),
                HttpStatusCode.BadRequest => BadRequest(result),
                _ => StatusCode((int)result.StatusCode, result)
            };
        }

    }
}
