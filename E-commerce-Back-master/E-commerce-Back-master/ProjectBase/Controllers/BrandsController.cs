using System.Security.Claims;
using DataEntity.Models;
using DataEntity.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectBase.Generic;
using ProjectBase.Services.IServices;

namespace ProjectBase.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly IUserProfileService _userProfileService;
        private readonly IBrandService _brandService;

        public BrandsController(IUserProfileService userProfileService, IHttpContextAccessor httpContextAccessor, IBrandService brandService)
        {
            _userProfileService = userProfileService;
            _brandService = brandService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBrands([FromQuery] BrandQueryModel query)
        {
            var brands = await _brandService.GetAllBrands(query);
            if (brands.Count == 0)
                return NotFound(ApiResponse<string>.FailedResponse("No brands found"));
            return Ok(ApiResponse<object>.SuccessResponse(brands, "Brands retrieved successfully."));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateBrand([FromBody] CreateBrandRequestViewModel request)
        {
            try
            {
                var createdBy = GetCurrentUserIdentifier();
                var vm = await _brandService.CreateBrandAsync(request, createdBy);
                return StatusCode(StatusCodes.Status201Created, ApiResponse<BrandViewModel>.SuccessResponse(vm, "Brand created successfully."));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<string>.FailedResponse(ex.Message));
            }
        }

        private string GetCurrentUserIdentifier()
        {
            var email = User?.FindFirst(ClaimTypes.Email)?.Value ?? User?.FindFirst("email")?.Value;
            if (!string.IsNullOrWhiteSpace(email)) return email;
            var id = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrWhiteSpace(id) ? "System" : id;
        }
    }
}
