using DataEntity.Models;
using DataEntity.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectBase.Generic;
using ProjectBase.Services.IServices;

namespace ProjectBase.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : BaseController
{
    private readonly ICartervice _Cartervice;

    public CartController(IConfiguration config, IHttpContextAccessor accessor, ICartervice Cartervice)
        : base(config, accessor)
    {
        _Cartervice = Cartervice;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddToCart([FromBody] CartViewModel model)
    {
        var userId = User?.Identity?.Name;
        if (userId == null)
            return Unauthorized(ApiResponse<string>.FailedResponse("Unauthorized"));

        await _Cartervice.AddToCart(model, userId);
        return Ok(ApiResponse<string>.SuccessResponse("Product added to cart."));
    }


    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetCartItems()
    {
        var userId = User?.Identity?.Name;
        if (userId == null)
            return Unauthorized(ApiResponse<string>.FailedResponse("Unauthorized"));

        var cartItems = await _Cartervice.GetCartItems(userId);


        return Ok(ApiResponse<List<Cart>>.SuccessResponse(cartItems));
        
    }


}
