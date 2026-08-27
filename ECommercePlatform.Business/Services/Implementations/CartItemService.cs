using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommercePlatform.Business.DTOs.CartItem;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations;

public class CartItemService : ICartItemService
{
    private readonly ICartItemRepository _cartItemRepository;
    private readonly IAuditLogService _auditLogService;

    public CartItemService(
        ICartItemRepository cartItemRepository,
        IAuditLogService auditLogService)
    {
        _cartItemRepository = cartItemRepository;
        _auditLogService = auditLogService;
    }

    public async Task<CartItemDto?> GetByIdAsync(long cartItemId)
    {
        if (cartItemId <= 0) return null;

        var item = await _cartItemRepository.GetByIdAsync(cartItemId);
        if (item == null) return null;

        return MapToDto(item);
    }

    public async Task<List<CartItemDto>> GetByCartIdAsync(long cartId)
    {
        if (cartId <= 0) return new List<CartItemDto>();

        var items = await _cartItemRepository.GetByCartIdAsync(cartId);
        return items.Select(MapToDto).ToList();
    }

    public async Task<CartItemDto> CreateAsync(CreateCartItemDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        if (dto.CartId <= 0)
            throw new InvalidOperationException("Invalid CartId.");

        if (dto.ProductVariantId <= 0)
            throw new InvalidOperationException("Invalid ProductVariantId.");

        if (dto.Quantity <= 0)
            throw new InvalidOperationException("Quantity must be greater than zero.");

        var existingItem = await _cartItemRepository.GetByCartAndVariantAsync(dto.CartId, dto.ProductVariantId);

        if (existingItem != null)
        {
            var oldQty = existingItem.Quantity;
            existingItem.Quantity += dto.Quantity;
            existingItem.UpdatedAt = DateTime.UtcNow;

            await _cartItemRepository.UpdateAsync(existingItem);

            await _auditLogService.LogAsync(
                userId: null,
                action: "UPDATE",
                entityName: nameof(CartItem),
                entityId: existingItem.CartItemId,
                oldValues: $"Quantity: {oldQty}",
                newValues: $"Quantity: {existingItem.Quantity}"
            );

            return MapToDto(existingItem);
        }

        var cartItem = new CartItem
        {
            CartId = dto.CartId,
            ProductVariantId = dto.ProductVariantId,
            Quantity = dto.Quantity,
            AddedAt = DateTime.UtcNow
        };

        await _cartItemRepository.AddAsync(cartItem);

        await _auditLogService.LogAsync(
            userId: null,
            action: "CREATE",
            entityName: nameof(CartItem),
            entityId: cartItem.CartItemId,
            oldValues: null,
            newValues: $"CartId: {dto.CartId}, VariantId: {dto.ProductVariantId}, Quantity: {dto.Quantity}"
        );

        return MapToDto(cartItem);
    }

    public async Task<CartItemDto?> UpdateAsync(long cartItemId, UpdateCartItemDto dto)
    {
        if (cartItemId <= 0 || dto == null) return null;

        if (dto.Quantity <= 0)
            throw new InvalidOperationException("Quantity must be greater than zero.");

        var item = await _cartItemRepository.GetByIdAsync(cartItemId);
        if (item == null) return null;

        var oldValues = $"Quantity: {item.Quantity}";

        item.Quantity = dto.Quantity;
        item.UpdatedAt = DateTime.UtcNow;

        await _cartItemRepository.UpdateAsync(item);

        await _auditLogService.LogAsync(
            userId: null,
            action: "UPDATE",
            entityName: nameof(CartItem),
            entityId: cartItemId,
            oldValues: oldValues,
            newValues: $"Quantity: {dto.Quantity}"
        );

        return MapToDto(item);
    }

    public async Task<bool> DeleteAsync(long cartItemId)
    {
        if (cartItemId <= 0) return false;

        var item = await _cartItemRepository.GetByIdAsync(cartItemId);
        if (item == null) return false;

        await _cartItemRepository.DeleteAsync(item);

        await _auditLogService.LogAsync(
            userId: null,
            action: "DELETE",
            entityName: nameof(CartItem),
            entityId: cartItemId,
            oldValues: $"CartId: {item.CartId}, VariantId: {item.ProductVariantId}, Quantity: {item.Quantity}",
            newValues: null
        );

        return true;
    }

    private static CartItemDto MapToDto(CartItem entity) => new()
    {
        CartItemId = entity.CartItemId,
        CartId = entity.CartId,
        ProductVariantId = entity.ProductVariantId,
        Quantity = entity.Quantity,
        AddedAt = entity.AddedAt,
        UpdatedAt = entity.UpdatedAt
    };
}