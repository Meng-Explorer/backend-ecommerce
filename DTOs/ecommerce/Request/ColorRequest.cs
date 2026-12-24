namespace WepApi.DTOs.ecommerce.Request;

public class ColorRequest
{
    public string? Name { get; set; }
    public string? HexCode { get; set; }
    public byte Status { get; set; } = 1;
}
