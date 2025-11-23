using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpskillApi.Data;
using UpskillApi.Models;
using UpskillApi.Helpers;
using UpskillApi.DTOs;

namespace UpskillApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly AppDbContext _ctx;

    public SkillsController(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    // GET /api/skills
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PaginationParams pagination)
    {
        var skills = await _ctx.Skills
                        .OrderBy(s => s.Name)
                        .Skip((pagination.Page - 1) * pagination.PageSize)
                        .Take(pagination.PageSize)
                        .ToListAsync();

        return Ok(skills.Select(s => new SkillDto(s.Id, s.Name)));
    }

    // POST /api/skills
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSkillDto skillDto)
    {
        if (await _ctx.Skills.AnyAsync(s => s.Name == skillDto.Name))
        {
            return BadRequest("Skill já existe.");
        }
        
        var skill = new Skill { Name = skillDto.Name };
        await _ctx.Skills.AddAsync(skill);
        await _ctx.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = skill.Id }, new SkillDto(skill.Id, skill.Name));
    }
    
    // GET /api/skills/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var skill = await _ctx.Skills.FirstOrDefaultAsync(s => s.Id == id);
        if (skill == null) return NotFound();
        return Ok(new SkillDto(skill.Id, skill.Name));
    }
}