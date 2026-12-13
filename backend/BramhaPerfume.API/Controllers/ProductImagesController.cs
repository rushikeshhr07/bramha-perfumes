
using BramhaPerfume.API.Data;
using BramhaPerfume.API.DTOs;
using BramhaPerfume.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BramhaPerfume.API.Controllers;

[ApiController]
[Route("api/product-images")]
public class ProductImagesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductImagesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/product-images
    // Optional filter: productId
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductImageResponse>>> GetAll(
        [FromQuery] int? productId = null)
    {
        var query = _context.ProductImages
            .AsNoTracking()
            .Include(i => i.Product)
            .AsQueryable();

        if (productId.HasValue)
        {
            query = query.Where(i => i.ProductId == productId.Value);
        }

        var images = await query
            .OrderBy(i => i.ProductId)
            .ThenBy(i => i.SortOrder)
            .Select(i => new ProductImageResponse
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                ImageUrl = i.ImageUrl,
                AltText = i.AltText,
                SortOrder = i.SortOrder,
                IsPrimary = i.IsPrimary,
                CreatedAt = i.CreatedAt
            })
            .ToListAsync();

        return Ok(images);
    }

    // GET: api/product-images/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductImageResponse>> GetById(int id)
    {
        var image = await _context.ProductImages
            .AsNoTracking()
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (image == null)
        {
            return NotFound(new
            {
                message = "Product image not found."
            });
        }

        return Ok(MapToResponse(image));
    }

    // POST: api/product-images
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductImageResponse>> Create(
        [FromBody] ProductImageRequest request)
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

        var hasPrimaryImage = await _context.ProductImages
            .AnyAsync(i => i.ProductId == request.ProductId && i.IsPrimary);

        // First image becomes primary automatically.
        bool isPrimary = request.IsPrimary || !hasPrimaryImage;

        if (isPrimary)
        {
            var existingPrimaryImages = await _context.ProductImages
                .Where(i => i.ProductId == request.ProductId && i.IsPrimary)
                .ToListAsync();

            foreach (var existingImage in existingPrimaryImages)
            {
                existingImage.IsPrimary = false;
            }
        }

        var image = new ProductImage
        {
            ProductId = request.ProductId,
            ImageUrl = request.ImageUrl.Trim(),
            AltText = request.AltText?.Trim(),
            SortOrder = request.SortOrder,
            IsPrimary = isPrimary,
            CreatedAt = DateTime.UtcNow
        };

        _context.ProductImages.Add(image);
        await _context.SaveChangesAsync();

        await _context.Entry(image)
            .Reference(i => i.Product)
            .LoadAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = image.Id },
            MapToResponse(image)
        );
    }

    // PUT: api/product-images/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductImageResponse>> Update(
        int id,
        [FromBody] ProductImageRequest request)
    {
        var image = await _context.ProductImages
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (image == null)
        {
            return NotFound(new
            {
                message = "Product image not found."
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

        if (request.IsPrimary)
        {
            var existingPrimaryImages = await _context.ProductImages
                .Where(i =>
                    i.ProductId == request.ProductId &&
                    i.Id != id &&
                    i.IsPrimary)
                .ToListAsync();

            foreach (var existingImage in existingPrimaryImages)
            {
                existingImage.IsPrimary = false;
            }
        }

        image.ProductId = request.ProductId;
        image.ImageUrl = request.ImageUrl.Trim();
        image.AltText = request.AltText?.Trim();
        image.SortOrder = request.SortOrder;
        image.IsPrimary = request.IsPrimary;

        await _context.SaveChangesAsync();

        await _context.Entry(image)
            .Reference(i => i.Product)
            .LoadAsync();

        return Ok(MapToResponse(image));
    }

    // DELETE: api/product-images/1
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var image = await _context.ProductImages
            .FirstOrDefaultAsync(i => i.Id == id);

        if (image == null)
        {
            return NotFound(new
            {
                message = "Product image not found."
            });
        }

        int productId = image.ProductId;
        bool wasPrimary = image.IsPrimary;

        _context.ProductImages.Remove(image);

        // If primary image is deleted, promote the next image.
        if (wasPrimary)
        {
            var nextImage = await _context.ProductImages
                .Where(i => i.ProductId == productId && i.Id != id)
                .OrderBy(i => i.SortOrder)
                .ThenBy(i => i.Id)
                .FirstOrDefaultAsync();

            if (nextImage != null)
            {
                nextImage.IsPrimary = true;
            }
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Product image deleted successfully."
        });
    }

    // Mapping
    private static ProductImageResponse MapToResponse(
        ProductImage image)
    {
        return new ProductImageResponse
        {
            Id = image.Id,
            ProductId = image.ProductId,
            ProductName = image.Product?.Name,
            ImageUrl = image.ImageUrl,
            AltText = image.AltText,
            SortOrder = image.SortOrder,
            IsPrimary = image.IsPrimary,
            CreatedAt = image.CreatedAt
        };
    }
}
