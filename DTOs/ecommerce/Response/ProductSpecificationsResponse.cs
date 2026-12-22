namespace WepApi.DTOs.ecommerce.Response;

public class ProductSpecificationsResponse
{
    public int id { get; set; }
    public int productId { get; set; }
    public string? SpecName { get; set; }
    public string? SpecValue { get; set; }
}