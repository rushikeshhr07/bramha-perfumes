
using System.ComponentModel.DataAnnotations;

namespace BramhaPerfume.API.Models;

public class OrderStatusHistory
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public int? AdminUserId { get; set; }

    [MaxLength(30)]
    public string? PreviousStatus { get; set; }

    [Required, MaxLength(30)]
    public string NewStatus { get; set; } = string.Empty;

    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Order Order { get; set; } = null!;
    public AdminUser? AdminUser { get; set; }
}
