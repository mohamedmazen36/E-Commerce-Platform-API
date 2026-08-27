using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class OrderAddress
{
    public long OrderAddressId { get; set; }

    public long OrderId { get; set; }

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

    public virtual Order Order { get; set; } = null!;
}
