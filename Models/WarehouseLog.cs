using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeliverySystemApp.Models
{
    [Table("warehouse_logs")]
    public class WarehouseLog
    {
        [Column("id")]
        [Key]
        public int Id { get; set; }
        [Column("warehouse_id")]
        public int WarehouseId { get; set; }
        [Column("warehouse_name")]
        public string? WarehouseName { get; set; }
        [Column("product_id")]
        public int? ProductId { get; set; }
        [Column("product_name")]
        public string? ProductName { get; set; }
        [Column("action")]
        public string Action { get; set; } = string.Empty;
        [Column("old_quantity")]
        public int? OldQuantity { get; set; }
        [Column("new_quantity")]
        public int? NewQuantity { get; set; }
        [Column("timestamp", TypeName = "timestamp with time zone")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        [Column("user_id")]
        public string? UserId { get; set; }
        [Column("user_name")]
        public string? UserName { get; set; }
    }
}