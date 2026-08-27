using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IInventoryReservationRepository
    {
        Task<List<InventoryReservation>> GetAllAsync(int pageNumber = 1, int pageSize = 10);

        Task<InventoryReservation?> GetByIdAsync(long id);

        Task<List<InventoryReservation>> GetByInventoryIdAsync(long inventoryId);

        Task<List<InventoryReservation>> GetByOrderIdAsync(long orderId);

        Task AddAsync(InventoryReservation reservation);

        Task UpdateAsync(InventoryReservation reservation);

        Task<bool> DeleteAsync(InventoryReservation reservation);
    }
}
