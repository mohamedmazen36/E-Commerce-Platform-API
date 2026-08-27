using ECommercePlatform.Business.DTOs.ShipmentTrackingEvents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IShipmentTrackingEventService
    {
        Task<List<ShipmentTrackingEventDto>> GetAllAsync();

        Task<ShipmentTrackingEventDto?> GetByIdAsync(long id);

        Task<List<ShipmentTrackingEventDto>> GetByShipmentIdAsync(long shipmentId);

        Task<ShipmentTrackingEventDto?> AddAsync(ShipmentTrackingEventRequestDto dto);

        Task<bool> UpdateAsync(long id, ShipmentTrackingEventRequestDto dto);

        Task<bool> DeleteAsync(long id);
    }
}
