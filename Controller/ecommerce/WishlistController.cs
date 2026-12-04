using Microsoft.AspNetCore.Mvc;
using WepApi.DTOs.ecommerce.Request;
using WepApi.Helpers;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Controller.ecommerce;

[Route("[controller]")]
[ApiController]
public class WishlistController : ControllerBase
{
    private readonly IWishlistService _service;

    public WishlistController(IWishlistService service)
    {
        _service = service;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var data = await _service.GetAllAsynce(page, pageSize, cancellationToken);
        return ApiResponse.Success(data, "Categories retrieved successfully");
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var data = await _service.GetAllAsynce(cancellationToken);
        return ApiResponse.Success(data, "All categories retrieved successfully");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var data = await _service.GetByIdAsynce(id, cancellationToken);
        if (data == null)
        {
            return NotFound(ApiResponse.Error($"Category with ID {id} not found.", StatusCodes.Status404NotFound));
        }
        return ApiResponse.Success(data, "Category retrieved successfully");
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] WishlistRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.CreateAsynce(req, cancellationToken);
        return ApiResponse.Success(data, "Category created successfully");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] WishlistRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.UpdateAsynce(id, req, cancellationToken);
        return ApiResponse.Success(data, "Category updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteAsynce(id, cancellationToken);
        return ApiResponse.Success(result, "Category deleted successfully");
    }
    
}