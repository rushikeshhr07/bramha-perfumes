
using System.ComponentModel.DataAnnotations;

namespace BramhaPerfume.API.Models;

public class Order
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string OrderNumber { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public int? CouponId { get; set; }

    [Required, MaxLength(30)]
    public string OrderStatus { get; set; } = "Pending";

    [Required, MaxLength(30)]
    public string PaymentStatus { get; set; } = "Pending";

    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal ShippingAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }

    [Required, MaxLength(100)]
    public string ShippingFullName { get; set; } = string.Empty;

    [Required, MaxLength(15)]
    public string ShippingPhone { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    public string ShippingAddressLine1 { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? ShippingAddressLine2 { get; set; }

    [Required, MaxLength(100)]
    public string ShippingCity { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string ShippingState { get; set; } = string.Empty;

    [Required, MaxLength(10)]
    public string ShippingPostalCode { get; set; } = string.Empty;

    [MaxLength(100)]
    public string ShippingCountry { get; set; } = "India";

    public DateTime? PlacedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Customer Customer { get; set; } = null!;
    public Coupon? Coupon { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<OrderStatusHistory> StatusHistory { get; set; }
        = new List<OrderStatusHistory>();
}
