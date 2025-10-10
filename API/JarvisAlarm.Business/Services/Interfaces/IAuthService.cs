using System;
using JarvisAlarm.Business.Dtos;
using JarvisAlarm.Business.Utilities;
using JarvisAlarm.Data.Data.Models;

namespace JarvisAlarm.Business.Services.Interfaces;

public interface IAuthService
{
    Task<AppResponse<User>> UserLoginAsync(LoginDto loginDto);
    Task<AppResponse<User>> RegisterUserAsync(RegisterDto registerDto);
}
