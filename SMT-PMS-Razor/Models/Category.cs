using System.ComponentModel.DataAnnotations;

namespace AxovionPMS.Models;

public sealed class Category
{
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Category Name is required")]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    public string ColorBadge { get; set; } = "primary";
    public int ProductCount { get; set; }
}
