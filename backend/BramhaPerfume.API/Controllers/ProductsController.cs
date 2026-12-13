
using BramhaPerfume.API.Data;
using BramhaPerfume.API.DTOs;
using BramhaPerfume.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BramhaPerfume.API.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/products
    // Optional filters: activeOnly, categoryId, featuredOnly
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll(
        [FromQuery] bool activeOnly = false,
        [FromQuery] int? categoryId = null,
        [FromQuery] bool featuredOnly = false)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        if (activeOnly)
            query = query.Where(p => p.IsActive);

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (featuredOnly)
            query = query.Where(p => p.IsFeatured);

        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new ProductResponse
            {
                Id = p.Id,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                Name = p.Name,
                Slug = p.Slug,
                ShortDescription = p.ShortDescription,
                Description = p.Description,
                Brand = p.Brand,
                IsActive = p.IsActive,
                IsFeatured = p.IsFeatured,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .ToListAsync();

        return Ok(products);
    }

    // GET: api/products/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound(new { message = "Product not found." });

        return Ok(MapToResponse(product));
    }

    // POST: api/products
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> Create(
        [FromBody] ProductRequest request)
    {
        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == request.CategoryId);

        if (!categoryExists)
        {
            return BadRequest(new
            {
                message = "Invalid CategoryId. Category does not exist."
            });
        }

        var slug = NormalizeSlug(request.Slug);

        var slugExists = await _context.Products
            .AnyAsync(p => p.Slug == slug);

        if (slugExists)
        {
            return Conflict(new
            {
                message = "A product with this slug already exists."
            });
        }

        var product = new Product
        {
            CategoryId = request.CategoryId,
            Name = request.Name.Trim(),
            Slug = slug,
            ShortDescription = request.ShortDescription?.Trim(),
            Description = request.Description?.Trim(),
            Brand = request.Brand?.Trim(),
            IsActive = request.IsActive,
            IsFeatured = request.IsFeatured,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        await _context.Entry(product)
            .Reference(p => p.Category)
            .LoadAsync();

        var response = MapToResponse(product);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            response
        );
    }

    // PUT: api/products/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> Update(
        int id,
        [FromBody] ProductRequest request)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound(new { message = "Product not found." });

        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == request.CategoryId);

        if (!categoryExists)
        {
            return BadRequest(new
            {
                message = "Invalid CategoryId. Category does not exist."
            });
        }

        var slug = NormalizeSlug(request.Slug);

        var slugExists = await _context.Products
            .AnyAsync(p => p.Slug == slug && p.Id != id);

        if (slugExists)
        {
            return Conflict(new
            {
                message = "Another product with this slug already exists."
            });
        }

        product.CategoryId = request.CategoryId;
        product.Name = request.Name.Trim();
        product.Slug = slug;
        product.ShortDescription = request.ShortDescription?.Trim();
        product.Description = request.Description?.Trim();
        product.Brand = request.Brand?.Trim();
        product.IsActive = request.IsActive;
        product.IsFeatured = request.IsFeatured;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _context.Entry(product)
            .Reference(p => p.Category)
            .LoadAsync();

        return Ok(MapToResponse(product));
    }

    // DELETE: api/products/1
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound(new { message = "Product not found." });

        var hasVariants = await _context.ProductVariants
            .AnyAsync(v => v.ProductId == id);

        var hasImages = await _context.ProductImages
            .AnyAsync(i => i.ProductId == id);

        if (hasVariants || hasImages)
        {
            return BadRequest(new
            {
                message = "Cannot delete this product because it has variants or images. Remove them first."
            });
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Product deleted successfully." });
    }

    // Convert Product entity to response DTO
    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name,
            Name = product.Name,
            Slug = product.Slug,
            ShortDescription = product.ShortDescription,
            Description = product.Description,
            Brand = product.Brand,
            IsActive = product.IsActive,
            IsFeatured = product.IsFeatured,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    // Normalize slug
    private static string NormalizeSlug(string slug)
    {
        return string.Join(
            "-",
            slug.Trim()
                .ToLowerInvariant()
                .Split(
                    new[] { ' ', '-' },
                    StringSplitOptions.RemoveEmptyEntries
                )
        );
    }
}
