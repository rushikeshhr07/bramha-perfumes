
using BramhaPerfume.API.Data;
using BramhaPerfume.API.DTOs;
using BramhaPerfume.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BramhaPerfume.API.Controllers;

[ApiController]
[Route("api/product-variants")]
public class ProductVariantsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductVariantsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/product-variants
    // Optional filter: productId
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductVariantResponse>>> GetAll(
        [FromQuery] int? productId = null)
    {
        var query = _context.ProductVariants
            .AsNoTracking()
            .Include(v => v.Product)
            .AsQueryable();

        if (productId.HasValue)
        {
            query = query.Where(v => v.ProductId == productId.Value);
        }

        var variants = await query
            .OrderBy(v => v.ProductId)
            .ThenBy(v => v.SizeMl)
            .Select(v => new ProductVariantResponse
            {
                Id = v.Id,
                ProductId = v.ProductId,
                ProductName = v.Product.Name,
                SKU = v.SKU,
                VariantName = v.VariantName,
                SizeMl = v.SizeMl,
                Price = v.Price,
                CompareAtPrice = v.CompareAtPrice,
                CostPrice = v.CostPrice,
                StockQuantity = v.StockQuantity,
                LowStockThreshold = v.LowStockThreshold,
                IsActive = v.IsActive,
                CreatedAt = v.CreatedAt,
                UpdatedAt = v.UpdatedAt
            })
            .ToListAsync();

        return Ok(variants);
    }

    // GET: api/product-variants/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductVariantResponse>> GetById(int id)
    {
        var variant = await _context.ProductVariants
            .AsNoTracking()
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (variant == null)
        {
            return NotFound(new
            {
                message = "Product variant not found."
            });
        }

        return Ok(MapToResponse(variant));
    }

    // POST: api/product-variants
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductVariantResponse>> Create(
        [FromBody] ProductVariantRequest request)
    {
        var productExists = await _context.Products
            .AnyAsync(p => p.Id == request.ProductId);

        if (!productExists)
        {
            return BadRequest(new
            {
                message = "Invalid ProductId. Product does not exist."
            });
        }

        if (request.CompareAtPrice.HasValue &&
            request.CompareAtPrice.Value < request.Price)
        {
            return BadRequest(new
            {
                message = "CompareAtPrice should be greater than or equal to Price."
            });
        }

        var sku = NormalizeSku(request.SKU);

        var skuExists = await _context.ProductVariants
            .AnyAsync(v => v.SKU == sku);

        if (skuExists)
        {
            return Conflict(new
            {
                message = "This SKU already exists."
            });
        }

        var variant = new ProductVariant
        {
            ProductId = request.ProductId,
            SKU = sku,
            VariantName = request.VariantName.Trim(),
            SizeMl = request.SizeMl,
            Price = request.Price,
            CompareAtPrice = request.CompareAtPrice,
            CostPrice = request.CostPrice,
            StockQuantity = request.StockQuantity,
            LowStockThreshold = request.LowStockThreshold,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.ProductVariants.Add(variant);
        await _context.SaveChangesAsync();

        await _context.Entry(variant)
            .Reference(v => v.Product)
            .LoadAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = variant.Id },
            MapToResponse(variant)
        );
    }

    // PUT: api/product-variants/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductVariantResponse>> Update(
        int id,
        [FromBody] ProductVariantRequest request)
    {
        var variant = await _context.ProductVariants
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (variant == null)
        {
            return NotFound(new
            {
                message = "Product variant not found."
            });
        }

        var productExists = await _context.Products
            .AnyAsync(p => p.Id == request.ProductId);

        if (!productExists)
        {
            return BadRequest(new
            {
                message = "Invalid ProductId. Product does not exist."
            });
        }

        if (request.CompareAtPrice.HasValue &&
            request.CompareAtPrice.Value < request.Price)
        {
            return BadRequest(new
            {
                message = "CompareAtPrice should be greater than or equal to Price."
            });
        }

        var sku = NormalizeSku(request.SKU);

        var skuExists = await _context.ProductVariants
            .AnyAsync(v => v.SKU == sku && v.Id != id);

        if (skuExists)
        {
            return Conflict(new
            {
                message = "Another variant with this SKU already exists."
            });
        }

        variant.ProductId = request.ProductId;
        variant.SKU = sku;
        variant.VariantName = request.VariantName.Trim();
        variant.SizeMl = request.SizeMl;
        variant.Price = request.Price;
        variant.CompareAtPrice = request.CompareAtPrice;
        variant.CostPrice = request.CostPrice;
        variant.StockQuantity = request.StockQuantity;
        variant.LowStockThreshold = request.LowStockThreshold;
        variant.UpdatedAt = DateTime.UtcNow;
        variant.IsActive = request.IsActive;
        await _context.SaveChangesAsync();

        await _context.Entry(variant)
            .Reference(v => v.Product)
            .LoadAsync();

        return Ok(MapToResponse(variant));
    }

    // DELETE: api/product-variants/1
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var variant = await _context.ProductVariants
            .FirstOrDefaultAsync(v => v.Id == id);

        if (variant == null)
        {
            return NotFound(new
            {
                message = "Product variant not found."
            });
        }

        var hasInventoryMovements = await _context.InventoryMovements
            .AnyAsync(m => m.ProductVariantId == id);

        var hasOrderItems = await _context.OrderItems
            .AnyAsync(o => o.ProductVariantId == id);

        if (hasInventoryMovements || hasOrderItems)
        {
            return BadRequest(new
            {
                message = "Cannot delete this variant because it has inventory history or order records. Deactivate it instead."
            });
        }

        _context.ProductVariants.Remove(variant);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Product variant deleted successfully."
        });
    }

    // Mapping
    private static ProductVariantResponse MapToResponse(
        ProductVariant variant)
    {
        return new ProductVariantResponse
        {
            Id = variant.Id,
            ProductId = variant.ProductId,
            ProductName = variant.Product?.Name,
            SKU = variant.SKU,
            VariantName = variant.VariantName,
            SizeMl = variant.SizeMl,
            Price = variant.Price,
            CompareAtPrice = variant.CompareAtPrice,
            CostPrice = variant.CostPrice,
            StockQuantity = variant.StockQuantity,
            LowStockThreshold = variant.LowStockThreshold,
            IsActive = variant.IsActive,
            CreatedAt = variant.CreatedAt,
            UpdatedAt = variant.UpdatedAt
        };
    }

    private static string NormalizeSku(string sku)
    {
        return sku.Trim().ToUpperInvariant();
    }
}
