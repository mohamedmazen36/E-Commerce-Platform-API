using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommercePlatform.Business.DTOs.OrderItem;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations;

public class OrderItemService : IOrderItemService
{
    private readonly IOrderItemRepository _repository;
    private readonly IAuditLogService _auditLogService;

    public OrderItemService(
        IOrderItemRepository repository,
        IAuditLogService auditLogService)
    {
        _repository = repository;
        _auditLogService = auditLogService;
    }

    public async Task<OrderItemDto?> GetByIdAsync(long orderItemId)
    {
        var item = await _repository.GetByIdAsync(orderItemId);
        if (item == null) return null;

        return MapToDto(item);
    }

    public async Task<List<OrderItemDto>> GetByOrderIdAsync(long orderId)
    {
        var items = await _repository.GetByOrderIdAsync(orderId);
        return items.Select(MapToDto).ToList();
    }

    public async Task<OrderItemDto> CreateAsync(CreateOrderItemDto dto)
    {
        var orderItem = new OrderItem
        {
            OrderId = dto.OrderId,
            ProductVariantId = dto.ProductVariantId,
            ProductName = dto.ProductName,
            Sku = dto.Sku,
            UnitPrice = dto.UnitPrice,
            Quantity = dto.Quantity,
            DiscountAmount = dto.DiscountAmount
        };

        await _repository.AddAsync(orderItem);

        await _auditLogService.LogAsync(
            userId: null,
            action: "CREATE",
            entityName: nameof(OrderItem),
            entityId: orderItem.OrderItemId,
            oldValues: null,
            newValues: $"Order: {dto.OrderId}, SKU: {dto.Sku}, Qty: {dto.Quantity}, Price: {dto.UnitPrice}"
        );

        return MapToDto(orderItem);
    }

    public async Task<OrderItemDto?> UpdateAsync(long orderItemId, UpdateOrderItemDto dto)
    {
        var item = await _repository.GetByIdAsync(orderItemId);
        if (item == null) return null;

        var oldValues = $"Qty: {item.Quantity}, Price: {item.UnitPrice}, Discount: {item.DiscountAmount}";

        item.Quantity = dto.Quantity;
        item.UnitPrice = dto.UnitPrice;
        item.DiscountAmount = dto.DiscountAmount;

        await _repository.UpdateAsync(item);

        await _auditLogService.LogAsync(
            userId: null,
            action: "UPDATE",
            entityName: nameof(OrderItem),
            entityId: orderItemId,
            oldValues: oldValues,
            newValues: $"Qty: {dto.Quantity}, Price: {dto.UnitPrice}, Discount: {dto.DiscountAmount}"
        );

        return MapToDto(item);
    }

    public async Task<bool> DeleteAsync(long orderItemId)
    {
        var item = await _repository.GetByIdAsync(orderItemId);
        if (item == null) return false;

        await _repository.DeleteAsync(item);

        await _auditLogService.LogAsync(
            userId: null,
            action: "DELETE",
            entityName: nameof(OrderItem),
            entityId: orderItemId,
            oldValues: $"SKU: {item.Sku}, Quantity: {item.Quantity}",
            newValues: null
        );

        return true;
    }

    private static OrderItemDto MapToDto(OrderItem entity) => new()
    {
        OrderItemId = entity.OrderItemId,
        OrderId = entity.OrderId,
        ProductVariantId = entity.ProductVariantId,
        ProductName = entity.ProductName,
        Sku = entity.Sku,
        UnitPrice = entity.UnitPrice,
        Quantity = entity.Quantity,
        DiscountAmount = entity.DiscountAmount,
        LineTotal = entity.LineTotal
    };
}