namespace WepApi.DTOs.ecommerce.Response;

public class ColorResponse
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public string? HexCode { get; set; }
    public byte Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
