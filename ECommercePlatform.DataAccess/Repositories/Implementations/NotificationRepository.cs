using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public NotificationRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Notification>> GetByUserIdAsync(long userId)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Notification?> GetByIdAsync(long notificationId)
        {
            return await _context.Notifications
                .AsNoTracking()
                .FirstOrDefaultAsync(n =>
                    n.NotificationId == notificationId);
        }

        public async Task AddAsync(Notification notification)
        {
            await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> MarkNotificationAsReadAsync(
            long notificationId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n =>
                    n.NotificationId == notificationId);

            if (notification == null)
                return false;

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> DeleteAsync(long notificationId)
        {
            var notification = await _context.Notifications
                .FindAsync(notificationId);

            if (notification == null)
                return false;

            _context.Notifications.Remove(notification);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}