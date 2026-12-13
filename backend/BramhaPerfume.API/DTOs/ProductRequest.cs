
using System.ComponentModel.DataAnnotations;

namespace BramhaPerfume.API.DTOs;

public class ProductRequest
{
    [Required]
    public int CategoryId { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(170, MinimumLength = 2)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(250)]
    public string? ShortDescription { get; set; }

    public string? Description { get; set; }

    [StringLength(100)]
    public string? Brand { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsFeatured { get; set; } = false;
}
