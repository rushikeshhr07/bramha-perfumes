
using System.ComponentModel.DataAnnotations;

namespace BramhaPerfume.API.Models;

public class InventoryMovement
{
    public int Id { get; set; }

    public int ProductVariantId { get; set; }

    [Required, MaxLength(30)]
    public string MovementType { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [MaxLength(50)]
    public string? ReferenceType { get; set; }

    public int? ReferenceId { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ProductVariant ProductVariant { get; set; } = null!;
}
