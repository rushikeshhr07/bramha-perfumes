
using BramhaPerfume.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BramhaPerfume.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // 15 Database Tables

    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<CustomerAddress> CustomerAddresses => Set<CustomerAddress>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<InventoryMovement> InventoryMovements => Set<InventoryMovement>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<WebhookEvent> WebhookEvents => Set<WebhookEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Table Names

        modelBuilder.Entity<AdminUser>().ToTable("adminusers");
        modelBuilder.Entity<Category>().ToTable("categories");
        modelBuilder.Entity<Coupon>().ToTable("coupons");
        modelBuilder.Entity<CustomerAddress>().ToTable("customeraddresses");
        modelBuilder.Entity<Customer>().ToTable("customers");
        modelBuilder.Entity<InventoryMovement>().ToTable("inventorymovements");
        modelBuilder.Entity<OrderItem>().ToTable("orderitems");
        modelBuilder.Entity<Order>().ToTable("orders");
        modelBuilder.Entity<OrderStatusHistory>().ToTable("orderstatushistory");
        modelBuilder.Entity<Payment>().ToTable("payments");
        modelBuilder.Entity<ProductImage>().ToTable("productimages");
        modelBuilder.Entity<Product>().ToTable("products");
        modelBuilder.Entity<ProductVariant>().ToTable("productvariants");
        modelBuilder.Entity<SiteSetting>().ToTable("sitesettings");
        modelBuilder.Entity<WebhookEvent>().ToTable("webhookevents");

        // Unique Indexes

        modelBuilder.Entity<AdminUser>()
            .HasIndex(x => x.Email).IsUnique();

        modelBuilder.Entity<Customer>()
            .HasIndex(x => x.Email).IsUnique();

        modelBuilder.Entity<Category>()
            .HasIndex(x => x.Slug).IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(x => x.Slug).IsUnique();

        modelBuilder.Entity<ProductVariant>()
            .HasIndex(x => x.SKU).IsUnique();

        modelBuilder.Entity<Coupon>()
            .HasIndex(x => x.Code).IsUnique();

        modelBuilder.Entity<Order>()
            .HasIndex(x => x.OrderNumber).IsUnique();

        modelBuilder.Entity<SiteSetting>()
            .HasIndex(x => x.Key).IsUnique();

        modelBuilder.Entity<WebhookEvent>()
            .HasIndex(x => new { x.Provider, x.EventId }).IsUnique();

        // Decimal Precision

        modelBuilder.Entity<Coupon>()
            .Property(x => x.DiscountValue).HasPrecision(18, 2);

        modelBuilder.Entity<Coupon>()
            .Property(x => x.MinimumOrderAmount).HasPrecision(18, 2);

        modelBuilder.Entity<Coupon>()
            .Property(x => x.MaximumDiscountAmount).HasPrecision(18, 2);

        modelBuilder.Entity<ProductVariant>()
            .Property(x => x.Price).HasPrecision(18, 2);

        modelBuilder.Entity<ProductVariant>()
            .Property(x => x.CompareAtPrice).HasPrecision(18, 2);

        modelBuilder.Entity<ProductVariant>()
            .Property(x => x.CostPrice).HasPrecision(18, 2);

        modelBuilder.Entity<OrderItem>()
            .Property(x => x.UnitPrice).HasPrecision(18, 2);

        modelBuilder.Entity<OrderItem>()
            .Property(x => x.DiscountAmount).HasPrecision(18, 2);

        modelBuilder.Entity<OrderItem>()
            .Property(x => x.TotalPrice).HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.Subtotal).HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.DiscountAmount).HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.ShippingAmount).HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.TaxAmount).HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.TotalAmount).HasPrecision(18, 2);

        modelBuilder.Entity<Payment>()
            .Property(x => x.Amount).HasPrecision(18, 2);

        // Category Relationships

        modelBuilder.Entity<Category>()
            .HasOne(x => x.ParentCategory)
            .WithMany(x => x.SubCategories)
            .HasForeignKey(x => x.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Category>()
            .HasMany(x => x.Products)
            .WithOne(x => x.Category)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Customer Relationships

        modelBuilder.Entity<CustomerAddress>()
            .HasOne(x => x.Customer)
            .WithMany(x => x.Addresses)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Customer)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Coupon Relationship

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Coupon)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.CouponId)
            .OnDelete(DeleteBehavior.SetNull);

        // Product Relationships

        modelBuilder.Entity<ProductVariant>()
            .HasOne(x => x.Product)
            .WithMany(x => x.Variants)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductImage>()
            .HasOne(x => x.Product)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Inventory Relationship

        modelBuilder.Entity<InventoryMovement>()
            .HasOne(x => x.ProductVariant)
            .WithMany(x => x.InventoryMovements)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order Item Relationship

        modelBuilder.Entity<OrderItem>()
            .HasOne(x => x.Order)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(x => x.ProductVariant)
            .WithMany(x => x.OrderItems)
            .HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict);

        // Payment Relationship

        modelBuilder.Entity<Payment>()
            .HasOne(x => x.Order)
            .WithMany(x => x.Payments)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order Status History Relationships

        modelBuilder.Entity<OrderStatusHistory>()
            .HasOne(x => x.Order)
            .WithMany(x => x.StatusHistory)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderStatusHistory>()
            .HasOne(x => x.AdminUser)
            .WithMany(x => x.OrderStatusHistories)
            .HasForeignKey(x => x.AdminUserId)
            .OnDelete(DeleteBehavior.SetNull);

        // Additional Indexes

        modelBuilder.Entity<Order>()
            .HasIndex(x => x.CustomerId);

        modelBuilder.Entity<Order>()
            .HasIndex(x => x.CreatedAt);

        modelBuilder.Entity<Product>()
            .HasIndex(x => x.CategoryId);

        modelBuilder.Entity<CustomerAddress>()
            .HasIndex(x => x.CustomerId);

        modelBuilder.Entity<OrderItem>()
            .HasIndex(x => x.OrderId);

        modelBuilder.Entity<Payment>()
            .HasIndex(x => x.OrderId);

        modelBuilder.Entity<InventoryMovement>()
            .HasIndex(x => x.ProductVariantId);
    }
}
