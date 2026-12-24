using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WepApi.Models;

[Table("colors")]
public class Colors
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public long Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("name", TypeName = "varchar(100)")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(7)]
    [Column("hex_code", TypeName = "varchar(7)")]
    public string? HexCode { get; set; }

    [Column("status", TypeName = "tinyint")]
    public byte Status { get; set; } = 1;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public virtual ICollection<ProductColors> ProductColors { get; set; } = new List<ProductColors>();
}
