
using System.ComponentModel.DataAnnotations;

namespace BramhaPerfume.API.DTOs;

public class ProductImageRequest
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string ImageUrl { get; set; } = string.Empty;

    [StringLength(200)]
    public string? AltText { get; set; }

    [Range(0, 10000)]
    public int SortOrder { get; set; } = 0;

    public bool IsPrimary { get; set; } = false;
}
