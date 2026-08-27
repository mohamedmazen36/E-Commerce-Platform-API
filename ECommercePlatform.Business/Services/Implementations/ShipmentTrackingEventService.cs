using System.Text.Json;
using ECommercePlatform.Business.DTOs.ShipmentTrackingEvents;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class ShipmentTrackingEventService : IShipmentTrackingEventService
    {
        private readonly IShipmentTrackingEventRepository _trackingEventRepository;
        private readonly IAuditLogService _auditLogService;

        public ShipmentTrackingEventService(
            IShipmentTrackingEventRepository trackingEventRepository,
            IAuditLogService auditLogService)
        {
            _trackingEventRepository = trackingEventRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<ShipmentTrackingEventDto>> GetAllAsync()
        {
            var events = await _trackingEventRepository.GetAllAsync();

            return events.Select(e => new ShipmentTrackingEventDto
            {
                ShipmentTrackingEventId = e.ShipmentTrackingEventId,
                ShipmentId = e.ShipmentId,
                Status = e.Status,
                Location = e.Location,
                Description = e.Description,
                EventAt = e.EventAt
            }).ToList();
        }

        public async Task<ShipmentTrackingEventDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var trackingEvent = await _trackingEventRepository.GetByIdAsync(id);
            if (trackingEvent == null)
                return null;

            return new ShipmentTrackingEventDto
            {
                ShipmentTrackingEventId = trackingEvent.ShipmentTrackingEventId,
                ShipmentId = trackingEvent.ShipmentId,
                Status = trackingEvent.Status,
                Location = trackingEvent.Location,
                Description = trackingEvent.Description,
                EventAt = trackingEvent.EventAt
            };
        }

        public async Task<List<ShipmentTrackingEventDto>> GetByShipmentIdAsync(long shipmentId)
        {
            if (shipmentId <= 0)
                return new List<ShipmentTrackingEventDto>();

            var events = await _trackingEventRepository.GetByShipmentIdAsync(shipmentId);

            return events.Select(e => new ShipmentTrackingEventDto
            {
                ShipmentTrackingEventId = e.ShipmentTrackingEventId,
                ShipmentId = e.ShipmentId,
                Status = e.Status,
                Location = e.Location,
                Description = e.Description,
                EventAt = e.EventAt
            }).ToList();
        }

        public async Task<ShipmentTrackingEventDto?> AddAsync(ShipmentTrackingEventRequestDto dto)
        {
            if (dto == null || dto.ShipmentId <= 0)
                return null;

            var trackingEvent = new ShipmentTrackingEvent
            {
                ShipmentId = dto.ShipmentId,
                Status = dto.Status,
                Location = dto.Location,
                Description = dto.Description,
                EventAt = dto.EventAt ?? DateTime.UtcNow
            };

            await _trackingEventRepository.AddAsync(trackingEvent);

            await _auditLogService.LogAsync(
                userId: null,
                action: "CreateShipmentTrackingEvent",
                entityName: "ShipmentTrackingEvent",
                entityId: (int)trackingEvent.ShipmentTrackingEventId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return new ShipmentTrackingEventDto
            {
                ShipmentTrackingEventId = trackingEvent.ShipmentTrackingEventId,
                ShipmentId = trackingEvent.ShipmentId,
                Status = trackingEvent.Status,
                Location = trackingEvent.Location,
                Description = trackingEvent.Description,
                EventAt = trackingEvent.EventAt
            };
        }

        public async Task<bool> UpdateAsync(long id, ShipmentTrackingEventRequestDto dto)
        {
            if (id <= 0 || dto == null || dto.ShipmentId <= 0)
                return false;

            var trackingEvent = await _trackingEventRepository.GetByIdAsync(id);
            if (trackingEvent == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                trackingEvent.ShipmentId,
                trackingEvent.Status,
                trackingEvent.Location,
                trackingEvent.Description,
                trackingEvent.EventAt
            });

            trackingEvent.ShipmentId = dto.ShipmentId;
            trackingEvent.Status = dto.Status;
            trackingEvent.Location = dto.Location;
            trackingEvent.Description = dto.Description;
            if (dto.EventAt.HasValue)
                trackingEvent.EventAt = dto.EventAt.Value;

            await _trackingEventRepository.UpdateAsync(trackingEvent);

            await _auditLogService.LogAsync(
                userId: null,
                action: "UpdateShipmentTrackingEvent",
                entityName: "ShipmentTrackingEvent",
                entityId: (int)trackingEvent.ShipmentTrackingEventId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return true;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            if (id <= 0)
                return false;

            var trackingEvent = await _trackingEventRepository.GetByIdAsync(id);
            if (trackingEvent == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                trackingEvent.ShipmentId,
                trackingEvent.Status,
                trackingEvent.Location,
                trackingEvent.Description,
                trackingEvent.EventAt
            });

            var success = await _trackingEventRepository.DeleteAsync(trackingEvent);
            if (!success)
                return false;

            await _auditLogService.LogAsync(
                userId: null,
                action: "DeleteShipmentTrackingEvent",
                entityName: "ShipmentTrackingEvent",
                entityId: (int)id,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}