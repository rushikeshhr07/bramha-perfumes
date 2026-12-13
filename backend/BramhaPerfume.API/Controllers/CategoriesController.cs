
using BramhaPerfume.API.Data;
using BramhaPerfume.API.DTOs;
using BramhaPerfume.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BramhaPerfume.API.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/categories
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool? activeOnly = null)
    {
        var query = _context.Categories
            .AsNoTracking()
            .Include(c => c.ParentCategory)
            .AsQueryable();

        if (activeOnly == true)
        {
            query = query.Where(c => c.IsActive);
        }

        var categories = await query
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryResponse
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                ParentCategoryId = c.ParentCategoryId,
                ParentCategoryName = c.ParentCategory != null
                    ? c.ParentCategory.Name
                    : null,
                IsActive = c.IsActive,
                SortOrder = c.SortOrder,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            })
            .ToListAsync();

        return Ok(categories);
    }

    // GET: api/categories/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .Include(c => c.ParentCategory)
            .Where(c => c.Id == id)
            .Select(c => new CategoryResponse
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                ParentCategoryId = c.ParentCategoryId,
                ParentCategoryName = c.ParentCategory != null
                    ? c.ParentCategory.Name
                    : null,
                IsActive = c.IsActive,
                SortOrder = c.SortOrder,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            })
            .FirstOrDefaultAsync();

        if (category == null)
        {
            return NotFound(new
            {
                message = "Category not found."
            });
        }

        return Ok(category);
    }

    // POST: api/categories
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CategoryRequest request)
    {
        var name = request.Name.Trim();
        var slug = NormalizeSlug(request.Slug);

        if (string.IsNullOrWhiteSpace(slug))
        {
            return BadRequest(new
            {
                message = "A valid slug is required."
            });
        }

        bool slugExists = await _context.Categories
            .AnyAsync(c => c.Slug == slug);

        if (slugExists)
        {
            return Conflict(new
            {
                message = "This category slug already exists."
            });
        }

        if (request.ParentCategoryId.HasValue)
        {
            bool parentExists = await _context.Categories
                .AnyAsync(c => c.Id == request.ParentCategoryId.Value);

            if (!parentExists)
            {
                return BadRequest(new
                {
                    message = "Parent category not found."
                });
            }
        }

        var category = new Category
        {
            Name = name,
            Slug = slug,
            Description = request.Description?.Trim(),
            ParentCategoryId = request.ParentCategoryId,
            IsActive = request.IsActive,
            SortOrder = request.SortOrder,
            CreatedAt = DateTime.UtcNow
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = category.Id },
            new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                Description = category.Description,
                ParentCategoryId = category.ParentCategoryId,
                IsActive = category.IsActive,
                SortOrder = category.SortOrder,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            }
        );
    }

    // PUT: api/categories/1
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] CategoryRequest request)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
        {
            return NotFound(new
            {
                message = "Category not found."
            });
        }

        var name = request.Name.Trim();
        var slug = NormalizeSlug(request.Slug);

        if (string.IsNullOrWhiteSpace(slug))
        {
            return BadRequest(new
            {
                message = "A valid slug is required."
            });
        }

        bool slugExists = await _context.Categories
            .AnyAsync(c => c.Slug == slug && c.Id != id);

        if (slugExists)
        {
            return Conflict(new
            {
                message = "This category slug already exists."
            });
        }

        if (request.ParentCategoryId.HasValue)
        {
            int parentId = request.ParentCategoryId.Value;

            if (parentId == id)
            {
                return BadRequest(new
                {
                    message = "A category cannot be its own parent."
                });
            }

            bool parentExists = await _context.Categories
                .AnyAsync(c => c.Id == parentId);

            if (!parentExists)
            {
                return BadRequest(new
                {
                    message = "Parent category not found."
                });
            }

            if (await WouldCreateCycle(id, parentId))
            {
                return BadRequest(new
                {
                    message = "This parent selection would create a category cycle."
                });
            }
        }

        category.Name = name;
        category.Slug = slug;
        category.Description = request.Description?.Trim();
        category.ParentCategoryId = request.ParentCategoryId;
        category.IsActive = request.IsActive;
        category.SortOrder = request.SortOrder;
        category.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Category updated successfully."
        });
    }

    // DELETE: api/categories/1
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
        {
            return NotFound(new
            {
                message = "Category not found."
            });
        }

        bool hasSubCategories = await _context.Categories
            .AnyAsync(c => c.ParentCategoryId == id);

        if (hasSubCategories)
        {
            return Conflict(new
            {
                message = "Cannot delete category because it has subcategories."
            });
        }

        bool hasProducts = await _context.Products
            .AnyAsync(p => p.CategoryId == id);

        if (hasProducts)
        {
            return Conflict(new
            {
                message = "Cannot delete category because products are assigned to it."
            });
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Category deleted successfully."
        });
    }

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

    private async Task<bool> WouldCreateCycle(
        int categoryId,
        int proposedParentId)
    {
        var parentMap = await _context.Categories
            .AsNoTracking()
            .Select(c => new
            {
                c.Id,
                c.ParentCategoryId
            })
            .ToDictionaryAsync(c => c.Id, c => c.ParentCategoryId);

        int? currentId = proposedParentId;
        var visited = new HashSet<int>();

        while (currentId.HasValue)
        {
            if (currentId.Value == categoryId)
            {
                return true;
            }

            if (!visited.Add(currentId.Value))
            {
                return true;
            }

            if (!parentMap.TryGetValue(currentId.Value, out currentId))
            {
                break;
            }
        }

        return false;
    }
}
