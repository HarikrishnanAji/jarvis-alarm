using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JarvisAlarm.Data.Data.Models;

[Table("Alarms", Schema = "App")]
public class Alarm
{
    public int AlarmId { get; set; }
    public string Label { get; set; }
    [Required]
    public DateTimeOffset FireAt { get; set; }
    [Required]
    public bool IsRecurring { get; set; }
    public string CronExpr { get; set; }
    [Required]
    public bool Active { get; set; } = true;
    public DateTimeOffset Dc { get; set; } 
    public DateTimeOffset Lu { get; set; } 
    public DateTimeOffset? Dd { get; set; } 
    public short UserId { get; set; }
    public User Users { get; set; }
}
