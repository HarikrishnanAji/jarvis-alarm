using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JarvisAlarm.Business.Dtos;
using JarvisAlarm.Business.Helpers;
using JarvisAlarm.Business.Services.Interfaces;
using JarvisAlarm.Business.Utilities;
using JarvisAlarm.Data.Data.Models;
using JarvisAlarm.Data.Data.Repositories.Intefaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using static JarvisAlarm.Business.Utilities.Enums;

namespace JarvisAlarm.Business.Services;

public class AuthService: IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;
    public AuthService(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }


    public async Task<AppResponse<User>> UserLoginAsync(LoginDto loginDto)
    {
        var response = new AppResponse<User>();
        var userDetails = await _userRepository.GetUserByUserNameAsync(loginDto.UserName);
        if (userDetails != null)
        {
            var verifyPassword = PasswordHelper.VerifyPassword(loginDto.Password, userDetails.Password);
            if (verifyPassword)
            {
                await GenerateTokenAsync(loginDto);
                response.StatusCode = ResponseCode.Success;
                response.Message = "User LoggedIn";
                return response;
            }
            response.StatusCode = ResponseCode.BadRequest;
            response.Message = "Incorrect password";
        }
        return response;
    }

    public async Task<AppResponse<User>> RegisterUserAsync(RegisterDto registerDto)
    {
        var response = new AppResponse<User>();
        try
        {
            if (registerDto == null)
            {
                response.StatusCode = Enums.ResponseCode.BadRequest;
                response.Message = "User data is required";
            }
            var hashedPassword = PasswordHelper.HashPassword(registerDto.Password);

            User user = new User();
            user.UserName = registerDto.UserName;
            user.Email = registerDto.EmailId;
            user.Password = hashedPassword;
            user.IsAdmin = registerDto.RoleId;
            user.Dc = DateTime.Now;
            user.Lu = DateTime.Now;
            user.Active = true;
            user.Rv = Constants.RV_DEFALT_VALUE;
            response.Data = await _userRepository.CreateUser(user);
            response.Message = ErrorsAndMessages.USER_REGISTERED_SUCCESSFULLY;
            return response;
        }
        catch (ArgumentException ex)
        {
            response.StatusCode = ResponseCode.BadRequest;
            response.Message = ex.Message;
            return response;
        }
        catch (Exception ex)
        {
            response.StatusCode = ResponseCode.Failed;
            response.Message = ErrorsAndMessages.ERROR_OCCURED + ex.Message;
            return response;
        }
    }

    private async Task<string> GenerateTokenAsync(LoginDto loginDto)
    {
        var jwtConfig = _configuration.GetSection("JwtConfigs");
        var issuer = jwtConfig["Issuer"];
        var audience = jwtConfig["Audience"];
        var expiryTime = jwtConfig["ExpiryTime"];
        var key = jwtConfig["Key"];
        var claims = new[]
            {
                new Claim(ClaimTypes.Name,loginDto.UserName),
                // new Claim(ClaimTypes.Role,"Admin")
            };
        var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(Convert.ToDouble(expiryTime)),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
