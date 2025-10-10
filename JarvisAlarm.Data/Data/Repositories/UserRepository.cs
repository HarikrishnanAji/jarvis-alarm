using System;
using JarvisAlarm.Data.Data.Context;
using JarvisAlarm.Data.Data.Models;
using JarvisAlarm.Data.Data.Repositories.Base;
using JarvisAlarm.Data.Data.Repositories.Intefaces;
using Microsoft.EntityFrameworkCore;

namespace JarvisAlarm.Data.Data.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    private readonly AppDbContext _appDbContext;
    public UserRepository(AppDbContext appDbContext) : base(appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<bool> IsUserAnAdminAsync(string userName)
    {
        return await _appDbContext.Users.Where(x => x.IsAdmin == true && x.UserName == userName).AnyAsync();
    }
    public async Task<User> GetUserByUserNameAsync(string userName)
    {
        var result = await _appDbContext.Users.Where(u => u.UserName == userName && u.Active == true).FirstOrDefaultAsync();
        return result;
    }
    public async Task<User> CreateUser(User user)
    {
        return await AddAsync(user);
    }
}
