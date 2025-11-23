using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpskillApi.Data;
using UpskillApi.Models;
using UpskillApi.Helpers;
using UpskillApi.Services;
using UpskillApi.DTOs;

namespace UpskillApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _ctx;
    private readonly IAQueue _queue;

    public UsersController(AppDbContext ctx, IAQueue queue)
    {
        _ctx = ctx;
        _queue = queue;
    }

    // GET /api/users
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PaginationParams pagination)
    {
        var users = await _ctx.Users.Include(u => u.Skills)
                        .OrderBy(u => u.Id)
                        .Skip((pagination.Page - 1) * pagination.PageSize)
                        .Take(pagination.PageSize)
                        .ToListAsync();

        return Ok(users.Select(u => new UserDto(u.Id, u.Name, u.Email, u.ProfileSummary, u.Skills.Select(s => s.Id).ToList())));
    }

    // GET /api/users/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _ctx.Users.Include(u => u.Skills).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();
        return Ok(new UserDto(user.Id, user.Name, user.Email, user.ProfileSummary, user.Skills.Select(s => s.Id).ToList()));
    }

    // POST /api/users
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto userDto)
    {
        var skills = await _ctx.Skills.Where(s => userDto.SkillIds.Contains(s.Id)).ToListAsync();
        
        var user = new User
        {
            Name = userDto.Name,
            Email = userDto.Email,
            ProfileSummary = userDto.ProfileSummary,
            Skills = skills
        };

        await _ctx.Users.AddAsync(user);
        await _ctx.SaveChangesAsync();

        // Enfileira um trabalho de processamento IA para análise de perfil
        _queue.Enqueue(new IARequest { EntityType = "User", EntityId = user.Id });

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, new UserDto(user.Id, user.Name, user.Email, user.ProfileSummary, user.Skills.Select(s => s.Id).ToList()));
    }
}