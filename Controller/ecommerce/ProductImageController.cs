using Microsoft.AspNetCore.Mvc;
using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Helpers;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Controller.ecommerce;
[ApiController]
[Route("[controller]")]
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
        return ApiResponse.Success(data, "productImage retrieved successfully");
    }
    
    [HttpGet("all")]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var data = await _service.GetProductImagesAllAsync(cancellationToken);
        return ApiResponse.Success(data, "All categories retrieved successfully");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var data = await _service.GetProductImageByIdAsync(id, cancellationToken);
        if (data == null)
        {
            return NotFound(ApiResponse.Error($"Category with ID {id} not found.", StatusCodes.Status404NotFound));
        }
        return ApiResponse.Success(data, "Category retrieved successfully");
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromForm] ProductImageRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.CreateProductImageAsync(req, cancellationToken);
        return ApiResponse.Success(data, "Category created successfully");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromForm] ProductImageRequest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.UpdateProductImageAsync(id, req, cancellationToken);
        return ApiResponse.Success(data, "Category updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteProductImageAsync(id, cancellationToken);
        return ApiResponse.Success(result, "Category deleted successfully");
    }
    
}