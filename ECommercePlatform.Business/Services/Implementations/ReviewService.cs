using System.Text.Json;
using ECommercePlatform.Business.DTOs.Reviews;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IAuditLogService _auditLogService;

        public ReviewService(
            IReviewRepository reviewRepository,
            IAuditLogService auditLogService)
        {
            _reviewRepository = reviewRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<ReviewDto>> GetAllAsync()
        {
            var reviews = await _reviewRepository.GetAllAsync();

            return reviews.Select(r => new ReviewDto
            {
                ReviewId = r.ReviewId,
                ProductId = r.ProductId,
                UserId = r.UserId,
                OrderId = r.OrderId,
                Rating = r.Rating,
                Title = r.Title,
                Comment = r.Comment,
                ImageUrl = r.ImageUrl,
                IsApproved = r.IsApproved,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            }).ToList();
        }

        public async Task<ReviewDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
                return null;

            return new ReviewDto
            {
                ReviewId = review.ReviewId,
                ProductId = review.ProductId,
                UserId = review.UserId,
                OrderId = review.OrderId,
                Rating = review.Rating,
                Title = review.Title,
                Comment = review.Comment,
                ImageUrl = review.ImageUrl,
                IsApproved = review.IsApproved,
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt
            };
        }

        public async Task<List<ReviewDto>> GetByProductIdAsync(long productId)
        {
            if (productId <= 0)
                return new List<ReviewDto>();

            var reviews = await _reviewRepository.GetByProductIdAsync(productId);

            return reviews.Select(r => new ReviewDto
            {
                ReviewId = r.ReviewId,
                ProductId = r.ProductId,
                UserId = r.UserId,
                OrderId = r.OrderId,
                Rating = r.Rating,
                Title = r.Title,
                Comment = r.Comment,
                ImageUrl = r.ImageUrl,
                IsApproved = r.IsApproved,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            }).ToList();
        }

        public async Task<List<ReviewDto>> GetByUserIdAsync(long userId)
        {
            if (userId <= 0)
                return new List<ReviewDto>();

            var reviews = await _reviewRepository.GetByUserIdAsync(userId);

            return reviews.Select(r => new ReviewDto
            {
                ReviewId = r.ReviewId,
                ProductId = r.ProductId,
                UserId = r.UserId,
                OrderId = r.OrderId,
                Rating = r.Rating,
                Title = r.Title,
                Comment = r.Comment,
                ImageUrl = r.ImageUrl,
                IsApproved = r.IsApproved,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            }).ToList();
        }

        public async Task<ReviewDto?> AddAsync(ReviewRequestDto dto)
        {
            if (dto == null || dto.ProductId <= 0 || dto.UserId <= 0)
                return null;

            // التحقق من أن التقييم بين 1 و 5 (CK_Reviews_Rating)
            if (dto.Rating < 1 || dto.Rating > 5)
                return null;

            // التحقق من القيد الفريد (UQ_Reviews_User_Product)
            var existingReview = await _reviewRepository.GetByUserAndProductAsync(dto.UserId, dto.ProductId);
            if (existingReview != null)
                return null;

            var review = new Review
            {
                ProductId = dto.ProductId,
                UserId = dto.UserId,
                OrderId = dto.OrderId,
                Rating = dto.Rating,
                Title = dto.Title,
                Comment = dto.Comment,
                ImageUrl = dto.ImageUrl,
                IsApproved = dto.IsApproved,
                CreatedAt = DateTime.UtcNow
            };

            await _reviewRepository.AddAsync(review);

            await _auditLogService.LogAsync(
                userId: (int)dto.UserId,
                action: "CreateReview",
                entityName: "Review",
                entityId: (int)review.ReviewId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return new ReviewDto
            {
                ReviewId = review.ReviewId,
                ProductId = review.ProductId,
                UserId = review.UserId,
                OrderId = review.OrderId,
                Rating = review.Rating,
                Title = review.Title,
                Comment = review.Comment,
                ImageUrl = review.ImageUrl,
                IsApproved = review.IsApproved,
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt
            };
        }

        public async Task<bool> UpdateAsync(long id, ReviewRequestDto dto)
        {
            if (id <= 0 || dto == null || dto.ProductId <= 0 || dto.UserId <= 0)
                return false;

            if (dto.Rating < 1 || dto.Rating > 5)
                return false;

            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
                return false;

            // التحقق من عدم التعارض مع القيد الفريد في حالة تغيير المنتج أو المستخدم
            var existingReview = await _reviewRepository.GetByUserAndProductAsync(dto.UserId, dto.ProductId);
            if (existingReview != null && existingReview.ReviewId != id)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                review.ProductId,
                review.UserId,
                review.OrderId,
                review.Rating,
                review.Title,
                review.Comment,
                review.ImageUrl,
                review.IsApproved
            });

            review.ProductId = dto.ProductId;
            review.UserId = dto.UserId;
            review.OrderId = dto.OrderId;
            review.Rating = dto.Rating;
            review.Title = dto.Title;
            review.Comment = dto.Comment;
            review.ImageUrl = dto.ImageUrl;
            review.IsApproved = dto.IsApproved;
            review.UpdatedAt = DateTime.UtcNow;

            await _reviewRepository.UpdateAsync(review);

            await _auditLogService.LogAsync(
                userId: (int)dto.UserId,
                action: "UpdateReview",
                entityName: "Review",
                entityId: (int)review.ReviewId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return true;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            if (id <= 0)
                return false;

            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                review.ProductId,
                review.UserId,
                review.OrderId,
                review.Rating,
                review.Title,
                review.Comment,
                review.ImageUrl,
                review.IsApproved
            });

            var success = await _reviewRepository.DeleteAsync(review);
            if (!success)
                return false;

            await _auditLogService.LogAsync(
                userId: (int)review.UserId,
                action: "DeleteReview",
                entityName: "Review",
                entityId: (int)id,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}