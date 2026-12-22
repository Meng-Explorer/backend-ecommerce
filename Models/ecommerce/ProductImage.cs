using System.ComponentModel.DataAnnotations.Schema;

namespace WepApi.Models;

public class ProductImage
{
    public int Id { get; set; }
    
    // public Products? Products { get; set; }
    // public int ProductId  { get; set; }
    public int ProductId { get; set; }
    [ForeignKey(nameof(ProductId))]
    public Products? Products { get; set; }
    
    public string? ImageUrl { get; set; }
    public bool IsPrimary { get; set; }
    
    
}