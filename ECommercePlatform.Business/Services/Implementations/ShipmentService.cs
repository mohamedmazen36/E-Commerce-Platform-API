using System.Text.Json;
using ECommercePlatform.Business.DTOs.Shipments;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class ShipmentService : IShipmentService
    {
        private readonly IShipmentRepository _shipmentRepository;
        private readonly IAuditLogService _auditLogService;

        public ShipmentService(
            IShipmentRepository shipmentRepository,
            IAuditLogService auditLogService)
        {
            _shipmentRepository = shipmentRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<ShipmentDto>> GetAllAsync()
        {
            var shipments = await _shipmentRepository.GetAllAsync();

            return shipments.Select(s => new ShipmentDto
            {
                ShipmentId = s.ShipmentId,
                OrderId = s.OrderId,
                ShippingMethodId = s.ShippingMethodId,
                TrackingNumber = s.TrackingNumber,
                Status = s.Status,
                ShippedAt = s.ShippedAt,
                DeliveredAt = s.DeliveredAt,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            }).ToList();
        }

        public async Task<ShipmentDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var shipment = await _shipmentRepository.GetByIdAsync(id);
            if (shipment == null)
                return null;

            return new ShipmentDto
            {
                ShipmentId = shipment.ShipmentId,
                OrderId = shipment.OrderId,
                ShippingMethodId = shipment.ShippingMethodId,
                TrackingNumber = shipment.TrackingNumber,
                Status = shipment.Status,
                ShippedAt = shipment.ShippedAt,
                DeliveredAt = shipment.DeliveredAt,
                CreatedAt = shipment.CreatedAt,
                UpdatedAt = shipment.UpdatedAt
            };
        }

        public async Task<List<ShipmentDto>> GetByOrderIdAsync(long orderId)
        {
            if (orderId <= 0)
                return new List<ShipmentDto>();

            var shipments = await _shipmentRepository.GetByOrderIdAsync(orderId);

            return shipments.Select(s => new ShipmentDto
            {
                ShipmentId = s.ShipmentId,
                OrderId = s.OrderId,
                ShippingMethodId = s.ShippingMethodId,
                TrackingNumber = s.TrackingNumber,
                Status = s.Status,
                ShippedAt = s.ShippedAt,
                DeliveredAt = s.DeliveredAt,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            }).ToList();
        }

        public async Task<ShipmentDto?> AddAsync(ShipmentRequestDto dto)
        {
            if (dto == null || dto.OrderId <= 0 || dto.ShippingMethodId <= 0)
                return null;

            var shipment = new Shipment
            {
                OrderId = dto.OrderId,
                ShippingMethodId = dto.ShippingMethodId,
                TrackingNumber = dto.TrackingNumber,
                Status = dto.Status,
                ShippedAt = dto.ShippedAt,
                DeliveredAt = dto.DeliveredAt,
                CreatedAt = DateTime.UtcNow
            };

            await _shipmentRepository.AddAsync(shipment);

            await _auditLogService.LogAsync(
                userId: null,
                action: "CreateShipment",
                entityName: "Shipment",
                entityId: (int)shipment.ShipmentId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return new ShipmentDto
            {
                ShipmentId = shipment.ShipmentId,
                OrderId = shipment.OrderId,
                ShippingMethodId = shipment.ShippingMethodId,
                TrackingNumber = shipment.TrackingNumber,
                Status = shipment.Status,
                ShippedAt = shipment.ShippedAt,
                DeliveredAt = shipment.DeliveredAt,
                CreatedAt = shipment.CreatedAt,
                UpdatedAt = shipment.UpdatedAt
            };
        }

        public async Task<bool> UpdateAsync(long id, ShipmentRequestDto dto)
        {
            if (id <= 0 || dto == null || dto.OrderId <= 0 || dto.ShippingMethodId <= 0)
                return false;

            var shipment = await _shipmentRepository.GetByIdAsync(id);
            if (shipment == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                shipment.OrderId,
                shipment.ShippingMethodId,
                shipment.TrackingNumber,
                shipment.Status,
                shipment.ShippedAt,
                shipment.DeliveredAt
            });

            shipment.OrderId = dto.OrderId;
            shipment.ShippingMethodId = dto.ShippingMethodId;
            shipment.TrackingNumber = dto.TrackingNumber;
            shipment.Status = dto.Status;
            shipment.ShippedAt = dto.ShippedAt;
            shipment.DeliveredAt = dto.DeliveredAt;
            shipment.UpdatedAt = DateTime.UtcNow;

            await _shipmentRepository.UpdateAsync(shipment);

            await _auditLogService.LogAsync(
                userId: null,
                action: "UpdateShipment",
                entityName: "Shipment",
                entityId: (int)shipment.ShipmentId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return true;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            if (id <= 0)
                return false;

            var shipment = await _shipmentRepository.GetByIdAsync(id);
            if (shipment == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                shipment.OrderId,
                shipment.ShippingMethodId,
                shipment.TrackingNumber,
                shipment.Status,
                shipment.ShippedAt,
                shipment.DeliveredAt
            });

            var success = await _shipmentRepository.DeleteAsync(shipment);
            if (!success)
                return false;

            await _auditLogService.LogAsync(
                userId: null,
                action: "DeleteShipment",
                entityName: "Shipment",
                entityId: (int)id,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}