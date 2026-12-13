
using System.ComponentModel.DataAnnotations;

namespace BramhaPerfume.API.DTOs;

public class ProductVariantRequest
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string SKU { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string VariantName { get; set; } = string.Empty;

    [Range(1, 10000)]
    public int? SizeMl { get; set; }

    [Range(typeof(decimal), "0.01", "9999999")]
    public decimal Price { get; set; }

    [Range(typeof(decimal), "0.01", "9999999")]
    public decimal? CompareAtPrice { get; set; }

    [Range(typeof(decimal), "0.01", "9999999")]
    public decimal? CostPrice { get; set; }

    [Range(0, 1000000)]
    public int StockQuantity { get; set; }

    [Range(0, 1000000)]
    public int LowStockThreshold { get; set; } = 5;

    public bool IsActive { get; set; } = true;
}
