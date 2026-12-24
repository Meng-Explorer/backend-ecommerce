using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WepApi.Models;

[Table("product_colors")]
public class ProductColors
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public long Id { get; set; }

    [Required]
    [Column("product_id")]
    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public Products? Product { get; set; }

    [Required]
    [Column("color_id")]
    public long ColorId { get; set; }

    [ForeignKey(nameof(ColorId))]
    public Colors? Color { get; set; }

    [Column("qty")]
    public int? Qty { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
