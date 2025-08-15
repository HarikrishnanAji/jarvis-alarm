using System;
using JarvisAlarm.Data.Data.Context;

namespace JarvisAlarm.Data.Data.Repositories;

public class AlarmRepository
{
    private readonly AppDbContext _appDbContext;
    public AlarmRepository(AppDbContext appDbContext) 
    {
        _appDbContext = appDbContext;
    }
}
