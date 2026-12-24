namespace WepApi.DTOs.ecommerce.Response;

public class ProductResponse
{
    public int Id { get; set; }
    
    public string? Name { get; set; }
    public string? SKU { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; } 
    
    public int? CategoryId { get; set; }
    public CategoriesResponse? CategoryResponse { get; set; }
    public ProductImageResponse? ImageResponse { get; set; }
    public List<ProductSpecificationsResponse> Specifications { get; set; } = new();
    public List<ProductColorResponse> ProductColors { get; set; } = new();
}