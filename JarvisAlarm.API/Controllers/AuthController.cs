using System;
using System.ComponentModel.DataAnnotations;
using System.IO.Pipelines;
using JarvisAlarm.Business.Dtos;
using JarvisAlarm.Business.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using static JarvisAlarm.Business.Utilities.Enums;

namespace JarvisAlarm.API.Controllers;

[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IConfiguration _configuration;
    public AuthController(IAuthService authService, IConfiguration configuration)
    {
        _authService = authService;
        _configuration = configuration;
    }

    [Route("login")]
    [HttpPost]
    public async Task<IActionResult> LoginAsync([FromBody] LoginDto loginDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var response = await _authService.UserLoginAsync(loginDto);
        return response.StatusCode switch
        {
            ResponseCode.Success => Ok(response),
            ResponseCode.BadRequest => BadRequest(response),
            _ => StatusCode(500,response) 
        };
    }
    [Route("Register")]
    [HttpPost]
    public async Task<IActionResult> RegisterAsync([FromBody] RegisterDto registerDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var response = await _authService.RegisterUserAsync(registerDto);
        return response.StatusCode switch
        {
            ResponseCode.Success => Ok(response),
            ResponseCode.BadRequest => BadRequest(response),
            _ => StatusCode(500,response) 
        };
    }
}
