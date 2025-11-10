using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeliverySystemApp.Models;

[Table("orders")]
public partial class Order
{
    [Key]
    [Column("order_id")]
    public int OrderId { get; set; }

    [Column("client_id")]
    public int ClientId { get; set; }

    [Column("courier_id")]
    public int? CourierId { get; set; }

    [Column("picker_id")]
    public int? PickerId { get; set; }

    [Column("status")]
    public string Status { get; set; } = null!;

    [Column("registered_at")]
    public DateTimeOffset RegisteredAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("completed_at")]
    public DateTime? CompletedAt { get; set; }

    [Column("total_price")]
    public double? TotalPrice { get; set; }

    public virtual Client Client { get; set; } = null!;
    public virtual Employee? Courier { get; set; }
    public virtual ICollection<OrderHistory> OrderHistories { get; set; } = new List<OrderHistory>();
    public virtual Employee? Picker { get; set; }
    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
}