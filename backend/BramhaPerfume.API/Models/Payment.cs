
using System.ComponentModel.DataAnnotations;

namespace BramhaPerfume.API.Models;

public class Payment
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    [Required, MaxLength(50)]
    public string PaymentGateway { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? GatewayTransactionId { get; set; }

    [Required, MaxLength(30)]
    public string PaymentMethod { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string PaymentStatus { get; set; } = "Pending";

    public decimal Amount { get; set; }

    [MaxLength(3)]
    public string Currency { get; set; } = "INR";

    public string? GatewayResponse { get; set; }

    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Order Order { get; set; } = null!;
}
