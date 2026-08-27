using System.Text.Json;
using ECommercePlatform.Business.DTOs.Coupons;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class CouponService : ICouponService
    {
        private readonly ICouponRepository _couponRepository;
        private readonly IAuditLogService _auditLogService;

        public CouponService(
            ICouponRepository couponRepository,
            IAuditLogService auditLogService)
        {
            _couponRepository = couponRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<CouponDto>> GetAllAsync()
        {
            var coupons = await _couponRepository.GetAllAsync();

            return coupons.Select(c => new CouponDto
            {
                CouponId = c.CouponId,
                Code = c.Code,
                DiscountType = c.DiscountType,
                DiscountValue = c.DiscountValue,
                MinimumOrderAmount = c.MinimumOrderAmount,
                MaximumDiscountAmount = c.MaximumDiscountAmount,
                UsageLimit = c.UsageLimit,
                UsageLimitPerUser = c.UsageLimitPerUser,
                StartsAt = c.StartsAt,
                ExpiresAt = c.ExpiresAt,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            }).ToList();
        }

        public async Task<CouponDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var coupon = await _couponRepository.GetByIdAsync(id);
            if (coupon == null)
                return null;

            return new CouponDto
            {
                CouponId = coupon.CouponId,
                Code = coupon.Code,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                MinimumOrderAmount = coupon.MinimumOrderAmount,
                MaximumDiscountAmount = coupon.MaximumDiscountAmount,
                UsageLimit = coupon.UsageLimit,
                UsageLimitPerUser = coupon.UsageLimitPerUser,
                StartsAt = coupon.StartsAt,
                ExpiresAt = coupon.ExpiresAt,
                IsActive = coupon.IsActive,
                CreatedAt = coupon.CreatedAt,
                UpdatedAt = coupon.UpdatedAt
            };
        }

        public async Task<CouponDto?> GetByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return null;

            var coupon = await _couponRepository.GetByCodeAsync(code.Trim());
            if (coupon == null)
                return null;

            return new CouponDto
            {
                CouponId = coupon.CouponId,
                Code = coupon.Code,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                MinimumOrderAmount = coupon.MinimumOrderAmount,
                MaximumDiscountAmount = coupon.MaximumDiscountAmount,
                UsageLimit = coupon.UsageLimit,
                UsageLimitPerUser = coupon.UsageLimitPerUser,
                StartsAt = coupon.StartsAt,
                ExpiresAt = coupon.ExpiresAt,
                IsActive = coupon.IsActive,
                CreatedAt = coupon.CreatedAt,
                UpdatedAt = coupon.UpdatedAt
            };
        }

        public async Task<CouponDto?> AddAsync(CouponRequestDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Code))
                return null;

            // CK_Coupons_Dates: ExpiresAt > StartsAt
            if (dto.ExpiresAt <= dto.StartsAt)
                return null;

            // CK_Coupons_DiscountValue: DiscountValue > 0
            if (dto.DiscountValue <= 0)
                return null;

            // CK_Coupons_MaxDiscount: MaximumDiscountAmount > 0
            if (dto.MaximumDiscountAmount.HasValue && dto.MaximumDiscountAmount <= 0)
                return null;

            // CK_Coupons_MinimumOrder: MinimumOrderAmount >= 0
            if (dto.MinimumOrderAmount.HasValue && dto.MinimumOrderAmount < 0)
                return null;

            // CK_Coupons_UsageLimit: UsageLimit > 0
            if (dto.UsageLimit.HasValue && dto.UsageLimit <= 0)
                return null;

            // CK_Coupons_UsagePerUser: UsageLimitPerUser > 0
            if (dto.UsageLimitPerUser.HasValue && dto.UsageLimitPerUser <= 0)
                return null;

            // UQ_Coupons_Code
            var existingCoupon = await _couponRepository.GetByCodeAsync(dto.Code.Trim());
            if (existingCoupon != null)
                return null;

            var coupon = new Coupon
            {
                Code = dto.Code.Trim(),
                DiscountType = dto.DiscountType,
                DiscountValue = dto.DiscountValue,
                MinimumOrderAmount = dto.MinimumOrderAmount,
                MaximumDiscountAmount = dto.MaximumDiscountAmount,
                UsageLimit = dto.UsageLimit,
                UsageLimitPerUser = dto.UsageLimitPerUser,
                StartsAt = dto.StartsAt,
                ExpiresAt = dto.ExpiresAt,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _couponRepository.AddAsync(coupon);

            await _auditLogService.LogAsync(
                userId: null,
                action: "CreateCoupon",
                entityName: "Coupon",
                entityId: (int)coupon.CouponId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return new CouponDto
            {
                CouponId = coupon.CouponId,
                Code = coupon.Code,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                MinimumOrderAmount = coupon.MinimumOrderAmount,
                MaximumDiscountAmount = coupon.MaximumDiscountAmount,
                UsageLimit = coupon.UsageLimit,
                UsageLimitPerUser = coupon.UsageLimitPerUser,
                StartsAt = coupon.StartsAt,
                ExpiresAt = coupon.ExpiresAt,
                IsActive = coupon.IsActive,
                CreatedAt = coupon.CreatedAt,
                UpdatedAt = coupon.UpdatedAt
            };
        }

        public async Task<bool> UpdateAsync(long id, CouponRequestDto dto)
        {
            if (id <= 0 || dto == null || string.IsNullOrWhiteSpace(dto.Code))
                return false;

            if (dto.ExpiresAt <= dto.StartsAt || dto.DiscountValue <= 0)
                return false;

            if (dto.MaximumDiscountAmount.HasValue && dto.MaximumDiscountAmount <= 0)
                return false;

            if (dto.MinimumOrderAmount.HasValue && dto.MinimumOrderAmount < 0)
                return false;

            if (dto.UsageLimit.HasValue && dto.UsageLimit <= 0)
                return false;

            if (dto.UsageLimitPerUser.HasValue && dto.UsageLimitPerUser <= 0)
                return false;

            var coupon = await _couponRepository.GetByIdAsync(id);
            if (coupon == null)
                return false;

            var existingCoupon = await _couponRepository.GetByCodeAsync(dto.Code.Trim());
            if (existingCoupon != null && existingCoupon.CouponId != id)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                coupon.Code,
                coupon.DiscountType,
                coupon.DiscountValue,
                coupon.MinimumOrderAmount,
                coupon.MaximumDiscountAmount,
                coupon.UsageLimit,
                coupon.UsageLimitPerUser,
                coupon.StartsAt,
                coupon.ExpiresAt,
                coupon.IsActive
            });

            coupon.Code = dto.Code.Trim();
            coupon.DiscountType = dto.DiscountType;
            coupon.DiscountValue = dto.DiscountValue;
            coupon.MinimumOrderAmount = dto.MinimumOrderAmount;
            coupon.MaximumDiscountAmount = dto.MaximumDiscountAmount;
            coupon.UsageLimit = dto.UsageLimit;
            coupon.UsageLimitPerUser = dto.UsageLimitPerUser;
            coupon.StartsAt = dto.StartsAt;
            coupon.ExpiresAt = dto.ExpiresAt;
            coupon.IsActive = dto.IsActive;
            coupon.UpdatedAt = DateTime.UtcNow;

            await _couponRepository.UpdateAsync(coupon);

            await _auditLogService.LogAsync(
                userId: null,
                action: "UpdateCoupon",
                entityName: "Coupon",
                entityId: (int)coupon.CouponId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return true;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            if (id <= 0)
                return false;

            var coupon = await _couponRepository.GetByIdAsync(id);
            if (coupon == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                coupon.Code,
                coupon.DiscountType,
                coupon.DiscountValue,
                coupon.MinimumOrderAmount,
                coupon.MaximumDiscountAmount,
                coupon.UsageLimit,
                coupon.UsageLimitPerUser,
                coupon.StartsAt,
                coupon.ExpiresAt,
                coupon.IsActive
            });

            var success = await _couponRepository.DeleteAsync(coupon);
            if (!success)
                return false;

            await _auditLogService.LogAsync(
                userId: null,
                action: "DeleteCoupon",
                entityName: "Coupon",
                entityId: (int)id,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}