
using System.ComponentModel.DataAnnotations;

namespace BramhaPerfume.API.Models;

public class ProductVariant
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    [Required, MaxLength(50)]
    public string SKU { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string VariantName { get; set; } = string.Empty;

    public int? SizeMl { get; set; }

    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal? CostPrice { get; set; }

    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; } = 5;

    public int? WeightGrams { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Product Product { get; set; } = null!;

    public ICollection<InventoryMovement> InventoryMovements { get; set; }
        = new List<InventoryMovement>();

    public ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();
}
