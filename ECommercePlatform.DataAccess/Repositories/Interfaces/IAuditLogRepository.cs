using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog auditLog);

        Task<List<AuditLog>> GetAllAsync();

        Task<AuditLog?> GetByIdAsync(long id);

        Task<List<AuditLog>> GetByEntityAsync(string entityName, long entityId);
    }
}
