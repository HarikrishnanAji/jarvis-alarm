using System;
using JarvisAlarm.Data.Data.Context;
using JarvisAlarm.Data.Data.Models;
using JarvisAlarm.Data.Data.Repositories.Base;
using JarvisAlarm.Data.Data.Repositories.Intefaces;

namespace JarvisAlarm.Data.Data.Repositories;

public class AlarmRepository:BaseRepository<Alarm>,IAlarmRepository
{
    private readonly AppDbContext _appDbContext;
    public AlarmRepository(AppDbContext appDbContext):base(appDbContext)
    {
        _appDbContext = appDbContext;
    }
}
