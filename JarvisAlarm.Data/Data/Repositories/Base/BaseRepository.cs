using System;
using JarvisAlarm.Data.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace JarvisAlarm.Data.Data.Repositories.Base;

public class BaseRepository<T> where T : class
{
    private readonly AppDbContext _appDbContext;
    private readonly DbSet<T> _dbset;
    public BaseRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
        _dbset = _appDbContext.Set<T>();
    }
    public async Task<IEnumerable<T>> GetAsync()
    {
        return await _dbset.ToListAsync();
    }
    public async Task<T> GetByIdAsync(object id)
    {
        return await _dbset.FindAsync(id);
    }
    public async Task AddAsync(object entity)
    {
        try
        {
            await _appDbContext.AddAsync(entity);
            await _appDbContext.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new Exception(ex.StackTrace);
        }
    }
    public async Task UpdateAsync(object entity)
    {
        try
        {
            _appDbContext.Update(entity);
            await _appDbContext.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new Exception(ex.StackTrace);
        }
    }
    public async Task DeleteAsync(object entity)
    {
        try
        {
            _appDbContext.Update(entity);
            await _appDbContext.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new Exception(ex.StackTrace);
        }
    }
}
