using System.Text;
using JarvisAlarm.Business.Services;
using JarvisAlarm.Business.Services.Interfaces;
using JarvisAlarm.Data.Data.Context;
using JarvisAlarm.Data.Data.Repositories;
using JarvisAlarm.Data.Data.Repositories.Intefaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// builder.Services.AddSqlServer<AppDbContext>(Environment.GetEnvironmentVariable("APP_CONNECTION_STRING"));
builder.Services.AddSqlServer<AppDbContext>(builder.Configuration.GetConnectionString("APP_CONNECTION_STRING"));
builder.Services.AddTransient<IAuthService, AuthService>();
builder.Services.AddTransient<IAlarmRepository, AlarmRepository>();
builder.Services.AddTransient<IUserRepository, UserRepository>();

var configPath = Environment.GetEnvironmentVariable("JWT_CONFIG");
builder.Configuration.AddJsonFile(configPath, optional: false, reloadOnChange: true);

var jwtConfig = builder.Configuration.GetSection("JwtConfigs");
var issuer = jwtConfig["Issuer"];
var audience = jwtConfig["Audience"];
var expiryTime = jwtConfig["ExpiryTime"];
var key = jwtConfig["Key"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
        };
    });
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
