using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeShare.API.Data;
using RecipeShare.API.DTOs;

namespace RecipeShare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;
    public CategoriesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll()
    {
        var categories = await _db.Categories
            .Select(c => new CategoryDto(
                c.Id, c.Name, c.Slug, c.IconEmoji,
                c.Recipes.Count(r => r.IsPublished)))
            .ToListAsync();
        return Ok(categories);
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<CategoryDto>> GetBySlug(string slug)
    {
        var c = await _db.Categories.Include(x => x.Recipes).FirstOrDefaultAsync(x => x.Slug == slug);
        if (c == null) return NotFound();
        return Ok(new CategoryDto(c.Id, c.Name, c.Slug, c.IconEmoji, c.Recipes.Count(r => r.IsPublished)));
    }
}

[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly AppDbContext _db;
    public TagsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<TagDto>>> GetAll()
    {
        var tags = await _db.Tags
            .Select(t => new TagDto(t.Id, t.Name, t.Slug))
            .ToListAsync();
        return Ok(tags);
    }
}