using ECommercePlatform.Business.DTOs.AuditLogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IAuditLogService
    {
        Task LogAsync(
            long? userId,
            string action,
            string entityName,
            long? entityId,
            string? oldValues,
            string? newValues,
            string? ipAddress = null,
            string? userAgent = null);

        Task<List<AuditLogDto>> GetAllAsync();

        Task<AuditLogDto?> GetByIdAsync(long id);

        Task<List<AuditLogDto>> GetByEntityAsync(string entityName, long entityId);
    }
}
