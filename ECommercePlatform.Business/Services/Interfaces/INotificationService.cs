using ECommercePlatform.Business.DTOs.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface INotificationService
    {
        Task<List<NotificationDto>> GetUserNotificationsAsync(long userId);

        Task<NotificationDto?> GetNotificationByIdAsync(long notificationId);

        Task<NotificationDto> CreateNotificationAsync(NotificationRequestDto dto);

        Task<bool> MarkNotificationAsReadAsync(long notificationId);

        Task<bool> DeleteNotificationAsync(long notificationId);
    }
}
