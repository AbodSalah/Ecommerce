using System.Threading.Tasks;
using DataEntity.ViewModels.Promotions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectBase.Services.IServices;

namespace ProjectBase.Controllers
{
    [ApiController]
    [Route("api/admin/promotions")]
    [Authorize(Roles = "Admin")]
    public class PromotionsController : ControllerBase
    {
        private readonly IPromotionService _service;
        private readonly ILogger<PromotionsController> _logger;

        public PromotionsController(IPromotionService service, ILogger<PromotionsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetPromotions([FromQuery] PromotionFilterParams p)
            => Ok(await _service.GetAsync(p));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var res = await _service.GetByIdAsync(id);
            return res == null ? NotFound() : Ok(res);
        }

        // ====== CHANGED: Create uses PromotionCreateDto ======
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PromotionCreateDto dto)
        {
            try
            {
                var createdBy = User?.Identity?.Name ?? "system";
                var id = await _service.CreateAsync(dto, createdBy);
                return CreatedAtAction(nameof(GetById), new { id }, new { id });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Failed to create promotion");
                return BadRequest(new { message = ex.Message });
            }
        }

        // ====== CHANGED: Update uses PromotionUpdateDto ======
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] PromotionUpdateDto dto)
        {
            try
            {
                var ok = await _service.UpdateAsync(id, dto);
                return ok ? Ok(new { id }) : NotFound();
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Failed to update promotion {Id}", id);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> SoftDelete([FromRoute] int id)
        {
            var ok = await _service.SoftDeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/activate")]
        public async Task<IActionResult> Activate([FromRoute] int id)
            => (await _service.ActivateAsync(id)) ? Ok(new { id, status = 1 }) : NotFound();

        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> Deactivate([FromRoute] int id)
            => (await _service.DeactivateAsync(id)) ? Ok(new { id, status = 3 }) : NotFound();

   
        [HttpPatch("{id:int}/products")]
        public async Task<IActionResult> AssignProducts([FromRoute] int id, [FromBody] AssignProductsDto body)
        {
            if (body?.ProductIds == null) return BadRequest("ProductIds is required.");
            var count = await _service.AssignProductsAsync(id, body.ProductIds);
            return Ok(new { id, assigned = count });
        }

        [HttpDelete("{id:int}/products")]
        public async Task<IActionResult> ClearProducts([FromRoute] int id)
        {
            var count = await _service.ClearProductsAsync(id);
            return Ok(new { id, cleared = count });
        }

        [HttpPatch("{id:int}/target/all")]
        public async Task<IActionResult> TargetAll([FromRoute] int id, [FromBody] AssignAllDto body)
        {
            var count = await _service.AssignAllProductsAsync(
                id,
                includeInactiveProducts: body?.IncludeInactiveProducts ?? false,
                includeOutOfStock: body?.IncludeOutOfStock ?? true);

            return Ok(new { id, assigned = count, scope = "AllProducts" });
        }

        [HttpPatch("{id:int}/target/brands")]
        public async Task<IActionResult> TargetBrands([FromRoute] int id, [FromBody] AssignBrandsDto body)
        {
            if (body?.BrandIds == null) return BadRequest("BrandIds is required.");
            var count = await _service.AssignByBrandsAsync(id, body.BrandIds);
            return Ok(new { id, assigned = count, scope = "ByBrand" });
        }

        [HttpPatch("{id:int}/target/categories")]
        public async Task<IActionResult> TargetCategories([FromRoute] int id, [FromBody] AssignCategoriesDto body)
        {
            if (body?.CategoryIds == null) return BadRequest("CategoryIds is required.");
            var count = await _service.AssignByCategoriesAsync(id, body.CategoryIds);
            return Ok(new { id, assigned = count, scope = "ByCategory" });
        }
    }
}
