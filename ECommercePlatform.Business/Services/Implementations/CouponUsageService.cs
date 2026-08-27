using System.Text.Json;
using ECommercePlatform.Business.DTOs.CouponUsages;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class CouponUsageService : ICouponUsageService
    {
        private readonly ICouponUsageRepository _repository;
        private readonly ICouponRepository _couponRepository;
        private readonly IAuditLogService _auditLogService;

        public CouponUsageService(
            ICouponUsageRepository repository,
            ICouponRepository couponRepository,
            IAuditLogService auditLogService)
        {
            _repository = repository;
            _couponRepository = couponRepository;
            _auditLogService = auditLogService;
        }

        public async Task<CouponUsageDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var usage = await _repository.GetByIdAsync(id);
            if (usage == null)
                return null;

            return MapToDto(usage);
        }

        public async Task<CouponUsageDto?> GetByOrderIdAsync(long orderId)
        {
            if (orderId <= 0)
                return null;

            var usage = await _repository.GetByOrderIdAsync(orderId);
            if (usage == null)
                return null;

            return MapToDto(usage);
        }

        public async Task<List<CouponUsageDto>> GetByUserIdAsync(long userId)
        {
            if (userId <= 0)
                return new List<CouponUsageDto>();

            var usages = await _repository.GetByUserIdAsync(userId);
            return usages.Select(MapToDto).ToList();
        }

        public async Task<CouponUsageDto?> AddAsync(CouponUsageRequestDto dto)
        {
            if (dto == null || dto.CouponId <= 0 || dto.UserId <= 0 || dto.OrderId <= 0)
                return null;

            // CK_CouponUsages_Discount: DiscountAmount >= 0
            if (dto.DiscountAmount < 0)
                return null;

            // التحقق من وجود الكوبون وأنه فعال
            var coupon = await _couponRepository.GetByIdAsync(dto.CouponId);
            if (coupon == null || !coupon.IsActive)
                return null;

            // UQ_CouponUsages_Order: الكوبون لا يستخدم أكثر من مرة للطلب الواحد
            var existingUsage = await _repository.GetByOrderIdAsync(dto.OrderId);
            if (existingUsage != null)
                return null;

            var couponUsage = new CouponUsage
            {
                CouponId = dto.CouponId,
                UserId = dto.UserId,
                OrderId = dto.OrderId,
                DiscountAmount = dto.DiscountAmount,
                UsedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(couponUsage);

            await _auditLogService.LogAsync(
                userId: (int)dto.UserId,
                action: "CreateCouponUsage",
                entityName: "CouponUsage",
                entityId: (int)couponUsage.CouponUsageId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return MapToDto(couponUsage);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            if (id <= 0)
                return false;

            var usage = await _repository.GetByIdAsync(id);
            if (usage == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                usage.CouponId,
                usage.UserId,
                usage.OrderId,
                usage.DiscountAmount
            });

            var success = await _repository.DeleteAsync(usage);
            if (!success)
                return false;

            await _auditLogService.LogAsync(
                userId: (int)usage.UserId,
                action: "DeleteCouponUsage",
                entityName: "CouponUsage",
                entityId: (int)id,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }

        private static CouponUsageDto MapToDto(CouponUsage usage) => new()
        {
            CouponUsageId = usage.CouponUsageId,
            CouponId = usage.CouponId,
            UserId = usage.UserId,
            OrderId = usage.OrderId,
            DiscountAmount = usage.DiscountAmount,
            UsedAt = usage.UsedAt
        };
    }
}