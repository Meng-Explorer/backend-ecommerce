using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WepApi.DTOs.ecommerce.Request;
using WepApi.Helpers;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Controller.ecommerce;

[Route("api/[controller]")]
[ApiController]
public class WishlistController : ControllerBase
{
    private readonly IWishlistService _service;

    public WishlistController(IWishlistService service)
    {
        _service = service;
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyWishlistAsync(CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(ApiResponse.Error("Authentication required.", StatusCodes.Status401Unauthorized));
        }

        var data = await _service.GetByUserIdAsync(userId, cancellationToken);
        return ApiResponse.Success(data, "User wishlist retrieved successfully");
    }

    [Authorize]
    [HttpPost("my")]
    public async Task<IActionResult> AddMyWishlistAsync([FromBody] AddMyWishlistRequest req, CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(ApiResponse.Error("Authentication required.", StatusCodes.Status401Unauthorized));
        }

        var data = await _service.AddToWishlistAsync(userId, req.ProductId!.Value, cancellationToken);
        return ApiResponse.Success(data, "Product added to favorites successfully");
    }

    [Authorize]
    [HttpDelete("my/{productId:int}")]
    public async Task<IActionResult> RemoveMyWishlistAsync(int productId, CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(ApiResponse.Error("Authentication required.", StatusCodes.Status401Unauthorized));
        }

        var result = await _service.RemoveByUserAndProductAsync(userId, productId, cancellationToken);
        return ApiResponse.Success(result, "Product removed from favorites successfully");
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var data = await _service.GetAllAsynce(page, pageSize, cancellationToken);
        return ApiResponse.Success(data, "Wishlists retrieved successfully");
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var data = await _service.GetAllAsynce(cancellationToken);
        return ApiResponse.Success(data, "All wishlists retrieved successfully");
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var data = await _service.GetByIdAsynce(id, cancellationToken);
        if (data == null)
        {
            return NotFound(ApiResponse.Error($"Wishlist with ID {id} not found.", StatusCodes.Status404NotFound));
        }
        return ApiResponse.Success(data, "Wishlist retrieved successfully");
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] WishlistRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.CreateAsynce(req, cancellationToken);
        return ApiResponse.Success(data, "Wishlist created successfully");
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] WishlistRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.UpdateAsynce(id, req, cancellationToken);
        return ApiResponse.Success(data, "Wishlist updated successfully");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteAsynce(id, cancellationToken);
        return ApiResponse.Success(result, "Wishlist deleted successfully");
    }
    
}