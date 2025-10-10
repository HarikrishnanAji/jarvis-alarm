using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JarvisAlarm.Data.Data.Models;
[Table("Users", Schema = "Security")]
public class User
{
    public short UserId { get; set; }
    [Required]
    public string UserName { get; set; }
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public string Password { get; set; }
    public bool IsAdmin { get; set; }
    public short Rv { get; set; }
    public DateTime Dc { get; set; }
    public DateTime? Dd { get; set; }
    public DateTime Lu { get; set; }
    public List<Alarm> Alarms { get; set; }
}
