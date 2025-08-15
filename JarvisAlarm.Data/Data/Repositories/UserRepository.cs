using System;
using JarvisAlarm.Data.Data.Context;
using JarvisAlarm.Data.Data.Models;
using JarvisAlarm.Data.Data.Repositories.Base;
using JarvisAlarm.Data.Data.Repositories.Intefaces;

namespace JarvisAlarm.Data.Data.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    private readonly AppDbContext _appDbContext;
    public UserRepository(AppDbContext appDbContext) : base(appDbContext)
    {
        _appDbContext = appDbContext;
    }
    
}
