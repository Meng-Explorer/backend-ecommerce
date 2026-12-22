using Microsoft.AspNetCore.Mvc;
using WepApi.DTOs.ecommerce.Request;
using WepApi.Helpers;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Controller.ecommerce;

[ApiController]
[Route("api/[controller]")]
public class ProductSpecificationsController : ControllerBase
{
    private readonly IProductSpecificationService _service;

    public ProductSpecificationsController(IProductSpecificationService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetProductSpecificationsByPageAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var data = await _service.GetProductSpecificationsByPageAsync(page, pageSize, cancellationToken);
        return ApiResponse.Success(data, "Product specifications retrieved successfully");
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllProductSpecificationsAsync(CancellationToken cancellationToken = default)
    {
        var data = await _service.GetAllProductSpecificationsAsync(cancellationToken);
        return ApiResponse.Success(data, "All product specifications retrieved successfully");
    }

    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        var data = await _service.GetByProductIdAsync(productId, cancellationToken);
        return ApiResponse.Success(data, "Product specifications retrieved successfully");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var data = await _service.GetByIdAsync(id, cancellationToken);
        if (data == null)
        {
            return NotFound(ApiResponse.Error($"Product specification with ID {id} not found.", StatusCodes.Status404NotFound));
        }
        return ApiResponse.Success(data, "Product specification retrieved successfully");
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] ProductSpecificationsReqest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.CreateAsync(req, cancellationToken);
        return ApiResponse.Success(data, "Product specification created successfully");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] ProductSpecificationsReqest req, CancellationToken cancellationToken = default)
    {
        var data = await _service.UpdateAsync(id, req, cancellationToken);
        return ApiResponse.Success(data, "Product specification updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteAsync(id, cancellationToken);
        return ApiResponse.Success(result, "Product specification deleted successfully");
    }
}
