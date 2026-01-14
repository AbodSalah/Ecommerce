using DataEntity.Models;
using DataEntity.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectBase.Generic;
using ProjectBase.Services.IServices;
using System.Security.Claims;

namespace ProjectBase.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WishlistController : BaseController
{
    private readonly IWishlistervice _Wishlistervice;

    public WishlistController(IConfiguration config, IHttpContextAccessor accessor, IWishlistervice Wishlistervice)
        : base(config, accessor)
    {
        _Wishlistervice = Wishlistervice;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddToWishlist([FromBody] WishlistViewModel model)
    {
        var userId = User?.Claims
     .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "sub" || c.Type == "nameid")
     ?.Value;

        if (userId == null)
            return Unauthorized(ApiResponse<string>.FailedResponse("Unauthorized"));

        await _Wishlistervice.AddToWishlist(model, userId);
        return Ok(ApiResponse<string>.SuccessResponse("Product added to wishlist."));
    }
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetWishlistItems()
    {
        var userId = User?.Claims
     .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "sub" || c.Type == "nameid")
     ?.Value;

        if (userId == null)
            return Unauthorized(ApiResponse<string>.FailedResponse("Unauthorized"));

        var wishlistItems = await _Wishlistervice.GetWishlistItems(userId);



        return Ok(ApiResponse<List<Wishlist>>.SuccessResponse(wishlistItems));

    }

}
