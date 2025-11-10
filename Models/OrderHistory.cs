using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeliverySystemApp.Models;

[Table("order_history")]
public partial class OrderHistory
{
    [Key]
    [Column("history_id")]
    public int HistoryId { get; set; }

    [Column("order_id")]
    public int OrderId { get; set; }

    [Column("status")]
    public string? Status { get; set; }

    [Column("comment")]
    public string? Comment { get; set; }

    public virtual Order Order { get; set; } = null!;
}