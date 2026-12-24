namespace WepApi.DTOs.ecommerce.Response;

public class ProductColorResponse
{
    public long Id { get; set; }
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public long ColorId { get; set; }
    public ColorResponse? Color { get; set; }
    public int? Qty { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
