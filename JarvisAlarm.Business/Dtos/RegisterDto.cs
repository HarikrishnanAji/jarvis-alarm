using System;
using System.ComponentModel.DataAnnotations;

namespace JarvisAlarm.Business.Dtos;

public class RegisterDto
{
    [Required(ErrorMessage = "UserName is required")]
    public string UserName { get; set; }
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string EmailId { get; set; }
    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
    public string Password { get; set; }
    public bool RoleId { get; set; }
}
