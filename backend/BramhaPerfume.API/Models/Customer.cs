
using System.ComponentModel.DataAnnotations;

namespace BramhaPerfume.API.Models;

public class Customer
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? LastName { get; set; }

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(15)]
    public string Phone { get; set; } = string.Empty;

    public string? PasswordHash { get; set; }

    public bool IsEmailVerified { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<CustomerAddress> Addresses { get; set; }
        = new List<CustomerAddress>();

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
