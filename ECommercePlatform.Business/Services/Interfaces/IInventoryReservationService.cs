using ECommercePlatform.Business.DTOs.InventoryReservations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IInventoryReservationService
    {
        Task<List<InventoryReservationDto>> GetAllAsync(int pageNumber = 1, int pageSize = 10);

        Task<InventoryReservationDto?> GetByIdAsync(long id);

        Task<List<InventoryReservationDto>> GetByInventoryIdAsync(long inventoryId);

        Task<List<InventoryReservationDto>> GetByOrderIdAsync(long orderId);

        Task<InventoryReservationDto?> AddAsync(InventoryReservationRequestDto dto);

        Task<bool> UpdateStatusAsync(long id, UpdateReservationStatusDto dto);

        Task<bool> DeleteAsync(long id);
    }
}
