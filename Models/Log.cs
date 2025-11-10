using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeliverySystemApp.Models;

[Table("logs")]
public partial class Log
{
    [Key]
    [Column("log_id")]
    public int LogId { get; set; }

    [Column("table_name")]
    public string? TableName { get; set; }

    [Column("operation")]
    public string? Operation { get; set; }

    [Column("record_id")]
    public int? RecordId { get; set; }

    [Column("old_data")]
    public string? OldData { get; set; }

    [Column("new_data")]
    public string? NewData { get; set; }

    [Column("log_time")]
    public DateTime? LogTime { get; set; }

    [Column("user_name")]
    public string? UserName { get; set; }
}