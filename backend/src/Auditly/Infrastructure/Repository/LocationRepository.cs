using Domain.Interface;
using Domain.Model;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repository
{
    public class LocationRepository : ILocationRepository
    {
        private readonly ConnectionDbContext _context;

        public LocationRepository(ConnectionDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Location>> GetAllAsync()
        {
            return await _context.Locations
                .FromSql($"SELECT * FROM get_all_locations()")
                .ToListAsync();
        }

        public async Task<Location?> GetByIdAsync(int id)
        {
            var result = await _context.Locations
                .FromSql($"SELECT * FROM get_location_by_id({id})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<Location?> AddAsync(Location location)
        {
            var created = await _context.Locations
                .FromSql($@"SELECT * FROM add_location(
                    {location.City}, {location.ZipCode}, {location.Address},
                    {location.CreatedAt}, {location.UpdatedAt}, {location.DeletedAt}::timestamptz)")
                .ToListAsync();

            return created.FirstOrDefault();
        }

        public async Task<Location?> UpdateAsync(Location location)
        {
            var updated = await _context.Locations
                .FromSql($@"SELECT * FROM update_location(
                    {location.Id}, {location.City}, {location.ZipCode}, {location.Address},
                    {location.CreatedAt}, {location.UpdatedAt}, {location.DeletedAt}::timestamptz)")
                .ToListAsync();

            return updated.FirstOrDefault();
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var result = await _context.Database
                .SqlQuery<bool>($"SELECT soft_delete_location({id}) AS \"Value\"")
                .ToListAsync();

            return result.FirstOrDefault();
        }
    }
}
