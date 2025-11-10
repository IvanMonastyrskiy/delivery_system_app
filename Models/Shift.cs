using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeliverySystemApp.Models;

[Table("shift")]
public partial class Shift
{
    [Key]
    [Column("shift_id")]
    public int ShiftId { get; set; }

    [Column("employee_id")]
    public int EmployeeId { get; set; }

    [Column("date")]
    public DateOnly Date { get; set; }

    [Column("time_start")]
    public TimeOnly TimeStart { get; set; }

    [Column("time_end")]
    public TimeOnly? TimeEnd { get; set; }

    [Column("status")]
    public string? Status { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}