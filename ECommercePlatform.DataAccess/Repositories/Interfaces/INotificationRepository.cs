using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface INotificationRepository
    {
        Task<List<Notification>> GetByUserIdAsync(long userId);

        Task<Notification?> GetByIdAsync(long notificationId);

        Task AddAsync(Notification notification);

        Task<bool> MarkNotificationAsReadAsync(long notificationId);

        Task<bool> DeleteAsync(long notificationId);
    }
}
