using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IWarehouseRepository
    {
        Task<List<Warehouse>> GetAllAsync();

        Task<Warehouse?> GetByIdAsync(int id);

        Task<Warehouse?> GetByCodeAsync(string code);

        Task AddAsync(Warehouse warehouse);

        Task UpdateAsync(Warehouse warehouse);

        Task<bool> DeleteAsync(Warehouse warehouse);
    }
}
