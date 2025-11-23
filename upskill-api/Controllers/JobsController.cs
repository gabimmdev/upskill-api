using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using UpskillApi.Data;
using UpskillApi.Models;
using UpskillApi.Helpers;
using UpskillApi.Services;
using UpskillApi.DTOs;

namespace UpskillApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly AppDbContext _ctx;
    private readonly IMemoryCache _cache;
    private readonly IAQueue _queue;

    public JobsController(AppDbContext ctx, IMemoryCache cache, IAQueue queue)
    {
        _ctx = ctx;
        _cache = cache;
        _queue = queue;
    }

    // GET /api/jobs?page=1&pageSize=10 (com cache e paginação)
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PaginationParams pagination)
    {
        if (pagination.PageSize > 50) return BadRequest("PageSize não pode exceder 50.");
        
        var cacheKey = $"jobs_page_{pagination.Page}_{pagination.PageSize}";
        if (!_cache.TryGetValue(cacheKey, out List<Job> jobs))
        {
            var query = _ctx.Jobs.Include(j => j.RequiredSkills)
                        .AsSplitQuery()
                        .OrderBy(j => j.Id);
            
            jobs = await query
                        .Skip((pagination.Page - 1) * pagination.PageSize)
                        .Take(pagination.PageSize)
                        .ToListAsync();

            _cache.Set(cacheKey, jobs, TimeSpan.FromMinutes(2));
        }

        return Ok(jobs);
    }

    // GET /api/jobs/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var job = await _ctx.Jobs.Include(j => j.RequiredSkills).FirstOrDefaultAsync(j => j.Id == id);
        if (job == null) return NotFound();
        return Ok(job);
    }

    // POST /api/jobs
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJobDto jobDto)
    {
        // Validação/Mapeamento
        var requiredSkills = await _ctx.Skills.Where(s => jobDto.RequiredSkillIds.Contains(s.Id)).ToListAsync();
        if (requiredSkills.Count != jobDto.RequiredSkillIds.Count)
        {
            return BadRequest("Uma ou mais skills não foram encontradas.");
        }

        var job = new Job 
        { 
            Title = jobDto.Title, 
            Company = jobDto.Company, 
            Description = jobDto.Description, 
            RequiredSkills = requiredSkills 
        };

        await _ctx.Jobs.AddAsync(job);
        await _ctx.SaveChangesAsync();
        
        // Invalida cache de listagem
        _cache.Remove("jobs_page_*"); // Implementação simples: você pode usar uma chave mais refinada

        // Enfileira um trabalho de processamento IA para análise da vaga
        _queue.Enqueue(new IARequest { EntityType = "Job", EntityId = job.Id });

        return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
    }
    
    // DELETE /api/jobs/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var job = await _ctx.Jobs.FirstOrDefaultAsync(j => j.Id == id);
        if (job == null) return NotFound();

        _ctx.Jobs.Remove(job);
        await _ctx.SaveChangesAsync();

        _cache.Remove("jobs_page_*");
        return NoContent();
    }
}