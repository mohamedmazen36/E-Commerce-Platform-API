using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.Addresses
{
    public class AddressDto
    {
        public long AddressId { get; set; }

        public long UserId { get; set; }

        public byte AddressType { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string? State { get; set; }

        public string Street { get; set; } = string.Empty;

        public string? BuildingNumber { get; set; }

        public string? ApartmentNumber { get; set; }

        public string? PostalCode { get; set; }

        public bool IsDefault { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
