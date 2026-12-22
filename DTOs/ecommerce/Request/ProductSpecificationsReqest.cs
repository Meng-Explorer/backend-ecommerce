namespace WepApi.DTOs.ecommerce.Request;

public class ProductSpecificationsReqest
{
    public int productId { get; set; }
    public string? SpecName { get; set; }
    public string? SpecValue { get; set; }
}