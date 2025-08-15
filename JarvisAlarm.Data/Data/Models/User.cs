using System;
using System.ComponentModel.DataAnnotations;

namespace JarvisAlarm.Data.Data.Models;

public class User
{
    public short UserId { get; set; }
    [Required]
    public string UserName { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public bool Active { get; set; }
    public short Rv { get; set; }
    public DateTime Dc { get; set; }
    public DateTime Dd { get; set; }
    public DateTime Lu { get; set; }
    public int CreatedByUid { get; set; }
}
