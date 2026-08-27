using ECommercePlatform.Business.DTOs.Shipments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IShipmentService
    {
        Task<List<ShipmentDto>> GetAllAsync();

        Task<ShipmentDto?> GetByIdAsync(long id);

        Task<List<ShipmentDto>> GetByOrderIdAsync(long orderId);

        Task<ShipmentDto?> AddAsync(ShipmentRequestDto dto);

        Task<bool> UpdateAsync(long id, ShipmentRequestDto dto);

        Task<bool> DeleteAsync(long id);
    }
}
