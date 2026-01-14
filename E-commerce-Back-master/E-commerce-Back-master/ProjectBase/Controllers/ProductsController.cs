using DataEntity.Models;
using DataEntity.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectBase.Generic;
using ProjectBase.Services.Helpers.Parameters;
using ProjectBase.Services.IServices;

namespace ProjectBase.Controllers
{
 
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : BaseController
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor,
            IProductService productService,
            ILogger<ProductsController> logger)
            : base(configuration, httpContextAccessor)
        {
            _productService = productService;
            _logger = logger;
        }

    
        [HttpGet]
        public async Task<IActionResult> GetAllProducts([FromQuery] ProductQueryModel query)
        {
            query.PageNumber = Math.Max(1, query.PageNumber);
            query.PageSize = Math.Max(1, query.PageSize);

            var result = await _productService.GetProductsAsync(query);
            _logger.LogInformation("Fetched public products with query {@Query}", query);

            return Ok(ApiResponse<object>.SuccessResponse(result, "Product fetched successfully"));
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductViewModel createProduct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.FailedResponse("Invalid product input"));

            try
            {
                var result = await _productService.CreateProduct(createProduct);
                _logger.LogInformation("Product created successfully: {@Product}", result);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Product created successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating product");
                return StatusCode(500, ApiResponse<object>.FailedResponse(ex.Message));
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts([FromQuery] string searchText, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var results = await _productService.SearchProductsAsync(searchText);
            var paged = results.Skip((page - 1) * size).Take(size).ToList();

            _logger.LogInformation("Search for products: {SearchText} | Returned {Count} results", searchText, paged.Count);

            return Ok(new
            {
                totalItems = results.Count,
                totalPages = (int)Math.Ceiling(results.Count / (double)size),
                currentPage = page,
                items = paged
            });
        }

 
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById([FromRoute] int id)
        {
            var product = await _productService.GetProductById(id);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {Id} not found (public get)", id);
                return NotFound(ApiResponse<object>.FailedResponse("Product not found"));
            }

            _logger.LogInformation("Product with ID {Id} fetched (public get)", id);
            return Ok(ApiResponse<object>.SuccessResponse(product, "Product fetched successfully"));
        }
 
        [HttpGet("filter")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetFilteredProducts([FromQuery] ProductFilterParameters parameters)
        {
            var (items, totalCount) = await _productService.GetFilteredProductsAsync(parameters);
            var totalPages = (int)Math.Ceiling(totalCount / (double)parameters.Size);

            _logger.LogInformation("Filtered products retrieved. Page {Page} of {TotalPages}", parameters.Page, totalPages);

            return Ok(new
            {
                totalItems = totalCount,
                totalPages,
                currentPage = parameters.Page,
                items
            });
        }

 
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct([FromRoute] int id, [FromBody] CreateProductViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.FailedResponse("Invalid product update input"));

            try
            {
                var result = await _productService.UpdateProduct(id, model);
                if (result == null)
                {
                    _logger.LogWarning("Product with ID {Id} not found for update", id);
                    return NotFound(ApiResponse<object>.FailedResponse("Product not found"));
                }

                _logger.LogInformation("Product with ID {Id} updated successfully", id);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Product updated successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating product with ID {Id}", id);
                return StatusCode(500, ApiResponse<object>.FailedResponse(ex.Message));
            }
        }

 
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProductStatus([FromRoute] int id, [FromQuery] bool status)
        {
            try
            {
                var result = await _productService.UpdateProductStatusAsync(id, status);
                if (result == null)
                {
                    _logger.LogWarning("Product with ID {Id} not found for status update", id);
                    return NotFound(ApiResponse<object>.FailedResponse("Product not found"));
                }

                _logger.LogInformation("Product status for ID {Id} updated to {Status}", id, status);
                return Ok(ApiResponse<ProductViewModel>.SuccessResponse(result, "Product status updated successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating status for product ID {Id}", id);
                return StatusCode(500, ApiResponse<object>.FailedResponse("Failed to update product status"));
            }
        }

 
        ///  Activate product (sets Status=true), keeps IsOutOfStock as-is.
  
        [HttpPatch("{id:int}/activate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActivateProduct([FromRoute] int id)
        {
            try
            {
                var result = await _productService.UpdateProductStatusAsync(id, true);
                if (result == null)
                {
                    _logger.LogWarning("Product with ID {Id} not found for activation", id);
                    return NotFound(ApiResponse<object>.FailedResponse("Product not found"));
                }

                _logger.LogInformation("Product with ID {Id} activated successfully", id);
                return Ok(ApiResponse<ProductViewModel>.SuccessResponse(result, "Product activated successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while activating product with ID {Id}", id);
                return StatusCode(500, ApiResponse<object>.FailedResponse("Failed to activate product"));
            }
        }

        // ==========================================
        // Four visibility states + restore endpoints
        // ==========================================

    
        /// (1) Available to everyone: (Status=true, IsOutOfStock=false).
 
        [HttpPatch("{id:int}/available")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetAvailable([FromRoute] int id)
        {
            var vm = await _productService.SetAvailableAsync(id);
            if (vm is null)
                return NotFound(ApiResponse<object>.FailedResponse("Product not found"));

            return Ok(ApiResponse<ProductViewModel>.SuccessResponse(vm, "Product set to Available (visible & in stock)."));
        }

 
        /// (2) Visible to everyone but out of stock: (Status=true, IsOutOfStock=true).
   
        [HttpPatch("{id:int}/out-of-stock")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetOutOfStockVisible([FromRoute] int id)
        {
            var vm = await _productService.SetOutOfStockVisibleAsync(id);
            if (vm is null)
                return NotFound(ApiResponse<object>.FailedResponse("Product not found"));

            return Ok(ApiResponse<ProductViewModel>.SuccessResponse(vm, "Product set to visible (out of stock)."));
        }

 
        /// (3) Soft-Hide: hidden from users, visible to admin: (Status=false, IsOutOfStock=true).
 
        [HttpPatch("{id:int}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SoftHide([FromRoute] int id)
        {
            var ok = await _productService.SoftDeleteProductAsync(id);
            if (!ok)
                return NotFound(ApiResponse<object>.FailedResponse("Product not found"));

            return Ok(ApiResponse<object>.SuccessResponse(null, "Product soft-hidden (hidden from users, visible to admin)."));
        }

 
        /// (4) Archive (Delete action): hidden from everyone: (Status=false, IsOutOfStock=false).
        /// Replaces physical delete with archival.
       
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Archive([FromRoute] int id)
        {
            var ok = await _productService.ArchiveAsync(id);
            if (!ok)
                return NotFound(ApiResponse<object>.FailedResponse("Product not found"));

            return Ok(ApiResponse<object>.SuccessResponse(null, "Product archived (hidden from admin and users)."));
        }

 
        /// Restore an archived product to visible state.
        /// - asOutOfStock=false => (Status=true, IsOutOfStock=false)   Available
        /// - asOutOfStock=true  => (Status=true, IsOutOfStock=true)    Visible but out of stock
  
        [HttpPatch("{id:int}/restore")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Restore([FromRoute] int id, [FromQuery] bool asOutOfStock = false)
        {
            var ok = await _productService.RestoreProductAsync(id, asOutOfStock);
            if (!ok)
                return NotFound(ApiResponse<object>.FailedResponse("Product not found or not archived"));

            return Ok(ApiResponse<object>.SuccessResponse(
                null,
                asOutOfStock ? "Product restored as visible (out of stock)." : "Product restored as visible (available)."
            ));
        }

 

 
        /// Toggle only IsOutOfStock (checkbox). Does not change Status.
        /// Body: { "is_out_of_stock": true/false }
  
        [HttpPatch("{id:int}/stock-status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStockStatus([FromRoute] int id, [FromBody] UpdateStockStatusRequestDTO body)
        {
            if (body is null)
                return BadRequest(ApiResponse<object>.FailedResponse("Body is required"));

            try
            {
                var result = await _productService.UpdateStockStatusAsync(id, body.IsOutOfStock);
                if (result == null)
                    return NotFound(ApiResponse<object>.FailedResponse("Product not found"));

                _logger.LogInformation("Product {Id} IsOutOfStock set to {Val}", id, body.IsOutOfStock);
                return Ok(ApiResponse<ProductViewModel>.SuccessResponse(result, "Product stock status updated successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating stock status for product {Id}", id);
                return StatusCode(500, ApiResponse<object>.FailedResponse("Failed to update product stock status"));
            }
        }

 

 
        /// List archived products only: (Status=false, IsOutOfStock=false).
  
        [HttpGet("archived")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetArchived([FromQuery] ProductFilterParameters parameters)
        {
            var (items, totalCount) = await _productService.GetArchivedProductsAsync(parameters);
            var totalPages = (int)Math.Ceiling(totalCount / (double)parameters.Size);

            return Ok(new
            {
                totalItems = totalCount,
                totalPages,
                currentPage = parameters.Page,
                items
            });
        }
    }
}
