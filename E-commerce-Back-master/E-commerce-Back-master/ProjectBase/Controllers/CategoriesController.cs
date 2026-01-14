using DataEntity.Models;
using DataEntity.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectBase.Generic;
using ProjectBase.Services.IServices;
using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore;
using ProjectBase.Core;
using ProjectBase.Services.Helpers;
using CollectionUtils = ProjectBase.Services.Helpers.CollectionUtils;

namespace ProjectBase.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICategoriesService _categoriesService;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(IConfiguration configuration, ICategoriesService categoriesService, ILogger<CategoriesController> logger)
    {
        _categoriesService = categoriesService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCategories()
    {
        _logger.LogInformation("Fetching all categories");
        var categories = await _categoriesService.GetAllCategories();
        if (categories == null || categories.Count == 0)
        {
            _logger.LogWarning("No categories found");
            return NotFound(ApiResponse<object>.FailedResponse("No categories found"));
        }
        return Ok(ApiResponse<object>.SuccessResponse(categories, "Successfully retrieved categories"));
    }

    [HttpGet("{id:int}/products")]
    public async Task<IActionResult> GetCategoryById(int id, [FromQuery] CategoryQueryModel query)
    {
        using (_logger.BeginScope("CategoryId: {CategoryId}", id))
        {
            _logger.LogInformation("Fetching category with ID {Id} and its products", id);
            var categoryData = await _categoriesService.GetCategoryProductsById(id, query);
            if (categoryData == null)
            {
                _logger.LogWarning("Category with ID {Id} not found", id);
                return NotFound(ApiResponse<object>.FailedResponse("No category found"));
            }
            return Ok(ApiResponse<object>.SuccessResponse(categoryData, "Successfully retrieved category with products"));
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateCategoryAsync([FromBody] CreateCategoryViewModel category)
    {
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid model state when creating category");
            return BadRequest(ApiResponse<object>.FailedResponse("Invalid category input"));
        }

        try
        {
            var newCategory = await _categoriesService.AddNewCategory(category);
            return CreatedAtAction(nameof(GetCategoryById), new { id = newCategory.Id },
                ApiResponse<object>.SuccessResponse(newCategory, "Successfully created new category"));
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Failed to create category: {Message}", ex.Message);
            return Conflict(ApiResponse<object>.FailedResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during category creation");
            return StatusCode(500, ApiResponse<object>.FailedResponse("Internal server error"));
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryViewModel model)
    {
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid model state when updating category ID {Id}", id);
            return BadRequest(ApiResponse<object>.FailedResponse("Invalid category update input"));
        }

        try
        {
            var updated = await _categoriesService.UpdateCategory(id, model);
            return Ok(ApiResponse<object>.SuccessResponse(updated, "Successfully updated category"));
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Update failed. CategoryId={Id}, Reason={Reason}", id, ex.Message);
            return NotFound(ApiResponse<object>.FailedResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating category with ID {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailedResponse("Internal server error"));
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        try
        {
            await _categoriesService.DeleteCategory(id);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Delete failed. CategoryId={Id}, Reason={Reason}", id, ex.Message);
            return NotFound(ApiResponse<object>.FailedResponse(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid delete attempt. CategoryId={Id}, Reason={Reason}", id, ex.Message);
            return BadRequest(ApiResponse<object>.FailedResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while deleting category with ID {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailedResponse("Internal server error"));
        }
    }
}
