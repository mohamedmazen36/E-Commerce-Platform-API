using System.Text.Json;
using ECommercePlatform.Business.DTOs.InventoryReservations;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class InventoryReservationService : IInventoryReservationService
    {
        private readonly IInventoryReservationRepository _repository;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IAuditLogService _auditLogService;

        public InventoryReservationService(
            IInventoryReservationRepository repository,
            IInventoryRepository inventoryRepository,
            IAuditLogService auditLogService)
        {
            _repository = repository;
            _inventoryRepository = inventoryRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<InventoryReservationDto>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            var items = await _repository.GetAllAsync(pageNumber, pageSize);
            return items.Select(MapToDto).ToList();
        }

        public async Task<InventoryReservationDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var reservation = await _repository.GetByIdAsync(id);
            if (reservation == null)
                return null;

            return MapToDto(reservation);
        }

        public async Task<List<InventoryReservationDto>> GetByInventoryIdAsync(long inventoryId)
        {
            if (inventoryId <= 0)
                return new List<InventoryReservationDto>();

            var items = await _repository.GetByInventoryIdAsync(inventoryId);
            return items.Select(MapToDto).ToList();
        }

        public async Task<List<InventoryReservationDto>> GetByOrderIdAsync(long orderId)
        {
            if (orderId <= 0)
                return new List<InventoryReservationDto>();

            var items = await _repository.GetByOrderIdAsync(orderId);
            return items.Select(MapToDto).ToList();
        }

        public async Task<InventoryReservationDto?> AddAsync(InventoryReservationRequestDto dto)
        {
            if (dto == null || dto.InventoryId <= 0 || dto.OrderId <= 0)
                return null;

            // CK_InventoryReservations_Quantity: Quantity > 0
            if (dto.Quantity <= 0)
                return null;

            var inventory = await _inventoryRepository.GetByIdAsync(dto.InventoryId);
            if (inventory == null)
                return null;

            var reservation = new InventoryReservation
            {
                InventoryId = dto.InventoryId,
                OrderId = dto.OrderId,
                Quantity = dto.Quantity,
                Status = dto.Status,
                ExpiresAt = dto.ExpiresAt,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(reservation);

            await _auditLogService.LogAsync(
                userId: null,
                action: "CreateInventoryReservation",
                entityName: "InventoryReservation",
                entityId: (int)reservation.InventoryReservationId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return MapToDto(reservation);
        }

        public async Task<bool> UpdateStatusAsync(long id, UpdateReservationStatusDto dto)
        {
            if (id <= 0 || dto == null)
                return false;

            var reservation = await _repository.GetByIdAsync(id);
            if (reservation == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                reservation.Status,
                reservation.ReleasedAt
            });

            reservation.Status = dto.Status;
            reservation.ReleasedAt = dto.ReleasedAt;

            await _repository.UpdateAsync(reservation);

            await _auditLogService.LogAsync(
                userId: null,
                action: "UpdateInventoryReservationStatus",
                entityName: "InventoryReservation",
                entityId: (int)reservation.InventoryReservationId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return true;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            if (id <= 0)
                return false;

            var reservation = await _repository.GetByIdAsync(id);
            if (reservation == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                reservation.InventoryId,
                reservation.OrderId,
                reservation.Quantity,
                reservation.Status,
                reservation.ExpiresAt,
                reservation.CreatedAt,
                reservation.ReleasedAt
            });

            var success = await _repository.DeleteAsync(reservation);
            if (!success)
                return false;

            await _auditLogService.LogAsync(
                userId: null,
                action: "DeleteInventoryReservation",
                entityName: "InventoryReservation",
                entityId: (int)id,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }

        private static InventoryReservationDto MapToDto(InventoryReservation reservation) => new()
        {
            InventoryReservationId = reservation.InventoryReservationId,
            InventoryId = reservation.InventoryId,
            OrderId = reservation.OrderId,
            Quantity = reservation.Quantity,
            Status = reservation.Status,
            ExpiresAt = reservation.ExpiresAt,
            CreatedAt = reservation.CreatedAt,
            ReleasedAt = reservation.ReleasedAt
        };
    }
}