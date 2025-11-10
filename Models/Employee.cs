using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeliverySystemApp.Models;

[Table("employee")]
public partial class Employee
{
    [Key]
    [Column("employee_id")]
    public int EmployeeId { get; set; }

    [Column("first_name")]
    [Required(ErrorMessage = "Имя обязательно для ввода")]
    [StringLength(20, ErrorMessage = "Слишком длинное имя")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Фамилия обязательна для ввода")]
    [Column("last_name")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "Номер обязателен для ввода")]
    [Phone(ErrorMessage = "Неверный формат номера телефона")]
    [Column("phone")]
    public string? Phone { get; set; }

    [Column("passport")]
    public string? Passport { get; set; }

    [Column("password")]
    public string? Password { get; set; }

    [Column("position_id")]
    public int PositionId { get; set; }

    public virtual ICollection<Order> OrderCouriers { get; set; } = new List<Order>();
    public virtual ICollection<Order> OrderPickers { get; set; } = new List<Order>();
    public virtual Position Position { get; set; } = null!;
    public virtual ICollection<Shift> Shifts { get; set; } = new List<Shift>();
}