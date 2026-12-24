using Microsoft.AspNetCore.Mvc;
using WepApi.DTOs.ecommerce.Request;
using WepApi.Helpers;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Controller.ecommerce;

[ApiController]
[Route("api/[controller]")]
public class ProductColorController : ControllerBase
{
    private readonly IProductColorService _service;

    public ProductColorController(IProductColorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetByPageAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var data = await _service.GetByPageAsync(page, pageSize, cancellationToken);
        return ApiResponse.Success(data, "Product colors retrieved successfully");
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var data = await _service.GetAllAsync(cancellationToken);
        return ApiResponse.Success(data, "All product colors retrieved successfully");
    }

    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        var data = await _service.GetByProductIdAsync(productId, cancellationToken);
        return ApiResponse.Success(data, "Product colors retrieved successfully");
    }

    [HttpGet("color/{colorId}")]
    public async Task<IActionResult> GetByColorIdAsync(long colorId, CancellationToken cancellationToken = default)
    {
        var data = await _service.GetByColorIdAsync(colorId, cancellationToken);
        return ApiResponse.Success(data, "Product colors retrieved successfully");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var data = await _service.GetByIdAsync(id, cancellationToken);
        if (data == null)
        {
            return NotFound(ApiResponse.Error($"ProductColor with ID {id} not found.", StatusCodes.Status404NotFound));
        }

        return ApiResponse.Success(data, "Product color retrieved successfully");
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] ProductColorRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.CreateAsync(req, cancellationToken);
        return ApiResponse.Success(data, "Product color created successfully");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(long id, [FromBody] ProductColorRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.UpdateAsync(id, req, cancellationToken);
        return ApiResponse.Success(data, "Product color updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteAsync(id, cancellationToken);
        return ApiResponse.Success(result, "Product color deleted successfully");
    }
}
