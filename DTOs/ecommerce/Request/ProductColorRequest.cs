namespace WepApi.DTOs.ecommerce.Request;

public class ProductColorRequest
{
    public int ProductId { get; set; }
    public long ColorId { get; set; }
    public int? Qty { get; set; }
}
