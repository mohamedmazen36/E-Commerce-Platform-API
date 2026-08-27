using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class AddressRepository : IAddressRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public AddressRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }
        public async Task<List<Address>> GetAllAsync()
        {
            return await _context.Addresses
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<List<Address>> GetAllByUserIdAsync(long userId)
        {
            return await _context.Addresses
                .AsNoTracking()
                .Where(a => a.UserId == userId)
                .ToListAsync();
        }

        public async Task<Address?> GetByIdAsync(long addressId)
        {
            return await _context.Addresses.FindAsync(addressId);
        }

        public async Task AddAsync(Address address)
        {
            if (address == null)
                throw new ArgumentNullException(nameof(address));

            await _context.Addresses.AddAsync(address);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Address address)
        {
            if (address == null)
                throw new ArgumentNullException(nameof(address));

            _context.Addresses.Update(address);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long addressId)
        {
            var address = await GetByIdAsync(addressId);
            if (address != null)
            {
                _context.Addresses.Remove(address);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UnsetDefaultAddressesAsync(long userId)
        {
            var defaultAddresses = await _context.Addresses
                .Where(a => a.UserId == userId && a.IsDefault)
                .ToListAsync();

            foreach (var addr in defaultAddresses)
            {
                addr.IsDefault = false;
            }

            if (defaultAddresses.Any())
            {
                await _context.SaveChangesAsync();
            }
        }
    }
}