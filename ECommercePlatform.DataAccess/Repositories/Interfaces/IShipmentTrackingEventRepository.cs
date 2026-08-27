using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IShipmentTrackingEventRepository
    {
        Task<List<ShipmentTrackingEvent>> GetAllAsync();

        Task<ShipmentTrackingEvent?> GetByIdAsync(long id);

        Task<List<ShipmentTrackingEvent>> GetByShipmentIdAsync(long shipmentId);

        Task AddAsync(ShipmentTrackingEvent trackingEvent);

        Task UpdateAsync(ShipmentTrackingEvent trackingEvent);

        Task<bool> DeleteAsync(ShipmentTrackingEvent trackingEvent);
    }
}