using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace DeliverySystemApp.Models;

[Table("address")]
public partial class Address
{
    [Key]
    [Column("address_id")]
    public int AddressId { get; set; }
    [Column("client_id")]
    public int ClientId { get; set; }
    [Column("city")]
    public string City { get; set; } = null!;
    [Column("street")]
    public string Street { get; set; } = null!;
    [Column("house")]
    public string House { get; set; } = null!;
    [Column("apartment")]
    public string? Apartment { get; set; }
    [Column("floor")]
    public string? Floor { get; set; }
    [Column("comment")]
    public string? Comment { get; set; }
    public virtual Client Client { get; set; } = null!;
}
