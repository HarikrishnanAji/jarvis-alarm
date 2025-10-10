using System;
using JarvisAlarm.Data.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace JarvisAlarm.Data.Data.Repositories.Base;

public class BaseRepository<T> where T : class
{
    private readonly AppDbContext _appDbContext;
    public BaseRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }
    public async Task<IEnumerable<T>> GetAsync()
    {
        return await _appDbContext.Set<T>().ToListAsync();
    }
    public async Task<T> GetByIdAsync(int id)
    {
        return await _appDbContext.Set<T>().FindAsync(id);
    }
    public async Task<T> AddAsync(T entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity));
        }
        await  _appDbContext.Set<T>().AddAsync(entity);
        await _appDbContext.SaveChangesAsync();
        return entity;
    }
    public async Task<T> UpdateAsync(T entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity));
        }
        _appDbContext.Set<T>().Update(entity);
        await _appDbContext.SaveChangesAsync();
        return entity;
    }
    public async Task<T> DeleteAsync(T entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity));
        }
        _appDbContext.Set<T>().Update(entity);
        await _appDbContext.SaveChangesAsync();
        return entity;
    }
}
