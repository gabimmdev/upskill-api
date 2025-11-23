using Microsoft.EntityFrameworkCore;
using UpskillApi.Data;

namespace UpskillApi.Repositories;

public class GenericRepository<T> where T : class
{
    private readonly AppDbContext _ctx;
    public GenericRepository(AppDbContext ctx) => _ctx = ctx;

    public IQueryable<T> Query() => _ctx.Set<T>().AsQueryable();
    public async Task<T?> GetByIdAsync(object id) => await _ctx.Set<T>().FindAsync(id);
    public async Task AddAsync(T entity) { _ctx.Set<T>().Add(entity); await _ctx.SaveChangesAsync(); }
    public async Task UpdateAsync(T entity) { _ctx.Set<T>().Update(entity); await _ctx.SaveChangesAsync(); }
    public async Task DeleteAsync(T entity) { _ctx.Set<T>().Remove(entity); await _ctx.SaveChangesAsync(); }
}