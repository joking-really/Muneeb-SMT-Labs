using System.ComponentModel.DataAnnotations;

namespace AxovionHardwareMvc.Models;

public sealed class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Product name")]
    public string Name { get; set; } = "";

    [Required]
    [StringLength(60)]
    public string Category { get; set; } = "";

    [StringLength(500)]
    public string Description { get; set; } = "";

    [Range(typeof(decimal), "0.01", "999999.99")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    [Display(Name = "Stock quantity")]
    public int Stock { get; set; }

    public string? ImagePath { get; set; }
}
