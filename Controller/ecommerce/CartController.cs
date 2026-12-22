using Microsoft.AspNetCore.Mvc;
using WepApi.DTOs.ecommerce.Request;
using WepApi.Helpers;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Controller.ecommerce;
[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{

    private readonly ICartService _service;

    public CartController(ICartService service)
    {
        _service = service;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var data = await _service.GetByPageCartAsync(page, pageSize, cancellationToken);
        return ApiResponse.Success(data, "Carts retrieved successfully");
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllNoPageAsync(CancellationToken cancellationToken = default)
    {
        var data = await _service.GetAllCartsAsync(cancellationToken);
        return ApiResponse.Success(data, "All carts retrieved successfully");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var data = await _service.GetCartByIdAsync(id, cancellationToken);
        return ApiResponse.Success(data, "Cart retrieved successfully");
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        var data = await _service.GetCartByUserIdAsync(userId, cancellationToken);
        return ApiResponse.Success(data, "Cart retrieved successfully");
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CartRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.CreateCartAsync(req, cancellationToken);
        return ApiResponse.Success(data, "Cart created successfully");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] CartRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.UpdateCartAsync(id, req, cancellationToken);
        return ApiResponse.Success(data, "Cart updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteCartByIdAsync(id, cancellationToken);
        return ApiResponse.Success(result, "Cart deleted successfully");
    }


}