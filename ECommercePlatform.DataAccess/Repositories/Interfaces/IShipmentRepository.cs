using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IShipmentRepository
    {
        Task<List<Shipment>> GetAllAsync();

        Task<Shipment?> GetByIdAsync(long id);

        Task<List<Shipment>> GetByOrderIdAsync(long orderId);

        Task AddAsync(Shipment shipment);

        Task UpdateAsync(Shipment shipment);

        Task<bool> DeleteAsync(Shipment shipment);
    }
}
