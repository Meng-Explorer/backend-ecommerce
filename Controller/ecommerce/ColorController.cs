using Microsoft.AspNetCore.Mvc;
using WepApi.DTOs.ecommerce.Request;
using WepApi.Helpers;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Controller.ecommerce;

[ApiController]
[Route("api/[controller]")]
public class ColorController : ControllerBase
{
    private readonly IColorService _service;

    public ColorController(IColorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetColorsByPageAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var data = await _service.GetColorsByPageAsync(page, pageSize, cancellationToken);
        return ApiResponse.Success(data, "Colors retrieved successfully");
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllColorsAsync(CancellationToken cancellationToken = default)
    {
        var data = await _service.GetAllColorsAsync(cancellationToken);
        return ApiResponse.Success(data, "All colors retrieved successfully");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var data = await _service.GetByIdAsync(id, cancellationToken);
        if (data == null)
        {
            return NotFound(ApiResponse.Error($"Color with ID {id} not found.", StatusCodes.Status404NotFound));
        }

        return ApiResponse.Success(data, "Color retrieved successfully");
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] ColorRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.CreateAsync(req, cancellationToken);
        return ApiResponse.Success(data, "Color created successfully");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(long id, [FromBody] ColorRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.UpdateAsync(id, req, cancellationToken);
        return ApiResponse.Success(data, "Color updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteAsync(id, cancellationToken);
        return ApiResponse.Success(result, "Color deleted successfully");
    }
}
