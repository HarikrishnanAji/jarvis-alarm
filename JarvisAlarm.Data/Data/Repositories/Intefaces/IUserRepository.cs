using System;
using JarvisAlarm.Data.Data.Models;

namespace JarvisAlarm.Data.Data.Repositories.Intefaces;

public interface IUserRepository
{
    Task<bool> IsUserAnAdminAsync(string userName);
    Task<User> GetUserByUserNameAsync(string userName);
    Task<User> CreateUser(User user);
}
