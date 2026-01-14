using System;
using System.Threading.Tasks;
using DataEntity.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectBase.Generic;
using ProjectBase.Services.IServices;

namespace ProjectBase.Controllers
{
    [Route("api/admin/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpGet("filter")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetFilteredUsers(
            [FromQuery] string? keyword,
            [FromQuery] bool? isActive,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            try
            {
                var (items, totalCount) = await _userService.GetFilteredUsersAsync(keyword, isActive, page, size);
                var totalPages = (int)Math.Ceiling(totalCount / (double)size);

                return Ok(new
                {
                    totalItems = totalCount,
                    totalPages,
                    currentPage = page,
                    items
                });
            }
            catch (Exception)
            {
                return StatusCode(500, ApiResponse<object>.FailedResponse("Failed to retrieve users"));
            }
        }

        [HttpGet("{userId}/profile")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserProfileWithOrders(
            string userId,
            [FromQuery] int page = 1,
            [FromQuery] int size = 5,
            [FromQuery] bool includeItems = false)
        {
            try
            {
                var (user, orders, total) = await _userService.GetUserProfileWithOrdersAsync(userId, page, size, includeItems);

                if (user == null)
                    return NotFound(ApiResponse<object>.FailedResponse("User not found or profile is missing"));

                var totalPages = (int)Math.Ceiling(total / (double)size);

                return Ok(ApiResponse<object>.SuccessResponse(new
                {
                    profile = user,
                    totalOrders = total,
                    currentPage = page,
                    totalPages,
                    includeItems,
                    orders
                }, "User profile retrieved successfully"));
            }
            catch (Exception)
            {
                return StatusCode(500, ApiResponse<object>.FailedResponse("Failed to retrieve user profile"));
            }
        }
    }
}
