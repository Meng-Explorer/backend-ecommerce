using Microsoft.AspNetCore.Mvc;
using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Helpers;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Controller.ecommerce;
[ApiController]
[Route("api/[controller]")]
public class ProductImageController : ControllerBase
{
    private readonly IProductImageService _service;
    public ProductImageController(IProductImageService service)
    {
        _service = service;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var data = await _service.GetProductImagesByPageAsync(page, pageSize, cancellationToken);
        return ApiResponse.Success(data, "Product images retrieved successfully");
    }
    
    [HttpGet("all")]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var data = await _service.GetProductImagesAllAsync(cancellationToken);
        return ApiResponse.Success(data, "All product images retrieved successfully");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var data = await _service.GetProductImageByIdAsync(id, cancellationToken);
        if (data == null)
        {
            return NotFound(ApiResponse.Error($"Product image with ID {id} not found.", StatusCodes.Status404NotFound));
        }
        return ApiResponse.Success(data, "Product image retrieved successfully");
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromForm] ProductImageRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.CreateProductImageAsync(req, cancellationToken);
        return ApiResponse.Success(data, "Product image created successfully");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromForm] ProductImageRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.UpdateProductImageAsync(id, req, cancellationToken);
        return ApiResponse.Success(data, "Product image updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteProductImageAsync(id, cancellationToken);
        return ApiResponse.Success(result, "Product image deleted successfully");
    }
    
}