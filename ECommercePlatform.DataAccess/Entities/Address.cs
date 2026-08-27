using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class Address
{
    public long AddressId { get; set; }

    public long UserId { get; set; }

    public byte AddressType { get; set; }

    public string FullName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string City { get; set; } = null!;

    public string? State { get; set; }

    public string Street { get; set; } = null!;

    public string? BuildingNumber { get; set; }

    public string? ApartmentNumber { get; set; }

    public string? PostalCode { get; set; }

    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
