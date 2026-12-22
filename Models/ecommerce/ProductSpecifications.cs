using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WepApi.Models;
[Table("TblProductSpecifications")]

public class ProductSpecifications
{
    [Key]
    [Required]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    
    [Required]
    public int ProductId { get; set; }
    [ForeignKey("ProductId")]
    public Products Product { get; set; }
    
    [MaxLength(150)]
    [Column("SpecName", TypeName = "varchar(150)")]
    public string SpecName { get; set; }
    
    [MaxLength(150)]
    [Column("SpecValue", TypeName = "varchar(150)")]
    public string SpecValue { get; set; }
}