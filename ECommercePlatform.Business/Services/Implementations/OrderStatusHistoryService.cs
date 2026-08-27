using ECommercePlatform.Business.DTOs.OrderStatusHistory;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommercePlatform.Application.Services;

public class OrderStatusHistoryService : IOrderStatusHistoryService
{
    private readonly IOrderStatusHistoryRepository _repository;
    private readonly IAuditLogService _auditLogService;

    public OrderStatusHistoryService(
        IOrderStatusHistoryRepository repository,
        IAuditLogService auditLogService)
    {
        _repository = repository;
        _auditLogService = auditLogService;
    }

    public async Task<OrderStatusHistoryDto?> GetByIdAsync(long historyId)
    {
        var history = await _repository.GetByIdAsync(historyId);
        if (history == null) return null;

        return MapToDto(history);
    }

    public async Task<List<OrderStatusHistoryDto>> GetByOrderIdAsync(long orderId)
    {
        var histories = await _repository.GetByOrderIdAsync(orderId);
        return histories.Select(MapToDto).ToList();
    }

    public async Task<OrderStatusHistoryDto> CreateAsync(CreateOrderStatusHistoryDto dto)
    {
        var history = new OrderStatusHistory
        {
            OrderId = dto.OrderId,
            OldStatus = dto.OldStatus,
            NewStatus = dto.NewStatus,
            ChangedByUserId = dto.ChangedByUserId,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(history);

        // تسجيل العملية في الـ AuditLog باستخدام التوقيع الصحيح
        await _auditLogService.LogAsync(
        userId: dto.ChangedByUserId,
        action: "CREATE", 
        entityName: nameof(OrderStatusHistory),
        entityId: history.OrderStatusHistoryId,
        oldValues: dto.OldStatus.HasValue ? $"Status: {dto.OldStatus}" : null,
        newValues: $"Status: {dto.NewStatus}"
);

        return MapToDto(history);
    }
    private static OrderStatusHistoryDto MapToDto(OrderStatusHistory entity) => new()
    {
        OrderStatusHistoryId = entity.OrderStatusHistoryId,
        OrderId = entity.OrderId,
        OldStatus = entity.OldStatus,
        NewStatus = entity.NewStatus,
        ChangedByUserId = entity.ChangedByUserId,
        Notes = entity.Notes,
        CreatedAt = entity.CreatedAt
    };
}