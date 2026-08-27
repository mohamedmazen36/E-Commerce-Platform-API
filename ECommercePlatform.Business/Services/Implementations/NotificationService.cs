using ECommercePlatform.Business.DTOs.Notifications;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using System.Text.Json;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repository;
        private readonly IAuditLogService _auditLogService;

        public NotificationService(
            INotificationRepository repository,
            IAuditLogService auditLogService)
        {
            _repository = repository;
            _auditLogService = auditLogService;
        }

        public async Task<List<NotificationDto>> GetUserNotificationsAsync(long userId)
        {
            if (userId <= 0)
                return new List<NotificationDto>();

            var notifications = await _repository.GetByUserIdAsync(userId);

            return notifications.Select(MapToDto).ToList();
        }

        public async Task<NotificationDto?> GetNotificationByIdAsync(long notificationId)
        {
            if (notificationId <= 0)
                return null;

            var notification = await _repository.GetByIdAsync(notificationId);

            if (notification == null)
                return null;

            return MapToDto(notification);
        }

        public async Task<NotificationDto> CreateNotificationAsync(
            NotificationRequestDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.UserId <= 0)
                throw new ArgumentException("Invalid User ID.");

            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Notification title is required.");

            if (string.IsNullOrWhiteSpace(dto.Message))
                throw new ArgumentException("Notification message is required.");

            var notification = new Notification
            {
                UserId = dto.UserId,
                Type = dto.Type,
                Title = dto.Title,
                Message = dto.Message,
                RelatedEntityType = dto.RelatedEntityType,
                RelatedEntityId = dto.RelatedEntityId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(notification);

            await _auditLogService.LogAsync(
                userId: null,
                action: "Create",
                entityName: "Notification",
                entityId: notification.NotificationId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(new
                {
                    notification.NotificationId,
                    notification.UserId,
                    notification.Type,
                    notification.Title,
                    notification.Message,
                    notification.RelatedEntityType,
                    notification.RelatedEntityId
                })
            );

            return MapToDto(notification);
        }

        public async Task<bool> MarkNotificationAsReadAsync(long notificationId)
        {
            if (notificationId <= 0)
                return false;

            var notification = await _repository.GetByIdAsync(notificationId);

            if (notification == null)
                return false;

            if (notification.IsRead)
                return true;

            var result = await _repository.MarkNotificationAsReadAsync(notificationId);

            if (!result)
                return false;

            await _auditLogService.LogAsync(
                userId: null,
                action: "MarkAsRead",
                entityName: "Notification",
                entityId: notificationId,
                oldValues: JsonSerializer.Serialize(new
                {
                    notification.IsRead,
                    notification.ReadAt
                }),
                newValues: JsonSerializer.Serialize(new
                {
                    IsRead = true,
                    ReadAt = DateTime.UtcNow
                })
            );

            return true;
        }

        public async Task<bool> DeleteNotificationAsync(long notificationId)
        {
            if (notificationId <= 0)
                return false;

            var notification = await _repository.GetByIdAsync(notificationId);

            if (notification == null)
                return false;

            var oldValues = JsonSerializer.Serialize(notification);

            var result = await _repository.DeleteAsync(notificationId);

            if (!result)
                return false;

            await _auditLogService.LogAsync(
                userId: null,
                action: "Delete",
                entityName: "Notification",
                entityId: notificationId,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }

        private static NotificationDto MapToDto(Notification notification)
        {
            return new NotificationDto
            {
                NotificationId = notification.NotificationId,
                UserId = notification.UserId,
                Type = notification.Type,
                Title = notification.Title,
                Message = notification.Message,
                IsRead = notification.IsRead,
                RelatedEntityType = notification.RelatedEntityType,
                RelatedEntityId = notification.RelatedEntityId,
                CreatedAt = notification.CreatedAt,
                ReadAt = notification.ReadAt
            };
        }
    }
}