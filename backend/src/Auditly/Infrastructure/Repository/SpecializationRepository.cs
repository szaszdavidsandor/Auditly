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
    public class SpecializationRepository : RepositoryBase, ISpecializationRepository
    {
        public SpecializationRepository(ConnectionDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Specialization>> GetAllAsync()
        {
            return await _context.Specializations
                .FromSql($"SELECT * FROM get_all_specializations()")
                .ToListAsync();
        }

        public async Task<Specialization?> GetByIdAsync(int id)
        {
            var result = await _context.Specializations
                .FromSql($"SELECT * FROM get_specialization_by_id({id})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<Specialization?> GetByNameAsync(string name)
        {
            var result = await _context.Specializations
                .FromSql($"SELECT * FROM get_specialization_by_name({name})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<Specialization?> AddAsync(Specialization specialization)
        {
            var created = await _context.Specializations
                .FromSql($@"SELECT * FROM add_specialization(
                    {specialization.Name}, {specialization.Description})")
                .ToListAsync();

            return created.FirstOrDefault();
        }

        public async Task<Specialization?> UpdateAsync(Specialization specialization)
        {
            var updated = await _context.Specializations
                .FromSql($@"SELECT * FROM update_specialization(
                    {specialization.Id}, {specialization.Name}, {specialization.Description})")
                .ToListAsync();

            return updated.FirstOrDefault();
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var result = await _context.Database
                .SqlQuery<bool>($"SELECT soft_delete_specialization({id}) AS \"Value\"")
                .ToListAsync();

            return result.FirstOrDefault();
        }
    }
}
