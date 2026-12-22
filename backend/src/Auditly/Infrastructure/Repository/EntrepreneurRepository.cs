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
    public class EntrepreneurRepository : IEntrepreneurRepository
    {
        private readonly ConnectionDbContext _context;
        //private readonly DbSet<Entrepreneur> _dbSet;

        public EntrepreneurRepository(ConnectionDbContext context)
        {
            _context = context;
            //_dbSet = _context.Set<Entrepreneur>();
        }

        public async Task<IEnumerable<Entrepreneur>> GetAllAsync()
        {
            return await _context.Entrepreneurs
                .FromSql($"SELECT * FROM get_all_entrepreneurs()")
                .ToListAsync();
        }

        public async Task<Entrepreneur?> GetByIdAsync(int id)
        {
            var result = await _context.Entrepreneurs
                .FromSql($"SELECT * FROM get_entrepreneur_by_id({id})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<Entrepreneur?> GetByTaxNumberAsync(string taxNumber)
        {
            var result = await _context.Entrepreneurs
                .FromSql($"SELECT * FROM get_entrepreneur_by_tax_number({taxNumber})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<Entrepreneur?> GetByCompanyNameAsync(string companyName)
        {
            var result = await _context.Entrepreneurs
                .FromSql($"SELECT * FROM get_entrepreneur_by_company_name({companyName})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<Entrepreneur?> AddAsync(Entrepreneur entrepreneur)
        {
            var created = await _context.Entrepreneurs
                .FromSql($@"SELECT * FROM add_entrepreneur(
                    {entrepreneur.UserId}, {entrepreneur.CompanyName}, {entrepreneur.TaxNumber},
                    {entrepreneur.LocationId}::integer, {entrepreneur.SpecializationId}::integer,
                    {entrepreneur.CreatedAt}, {entrepreneur.UpdatedAt}, {entrepreneur.IsDeleted},
                    {entrepreneur.DeletedAt}::timestamptz)")
                .ToListAsync();

            return created.FirstOrDefault();
        }

        public async Task<Entrepreneur?> UpdateAsync(Entrepreneur entrepreneur)
        {
            var updated = await _context.Entrepreneurs
                .FromSql($@"SELECT * FROM update_entrepreneur(
                    {entrepreneur.Id}, {entrepreneur.UserId}, {entrepreneur.CompanyName}, {entrepreneur.TaxNumber},
                    {entrepreneur.LocationId}::integer, {entrepreneur.SpecializationId}::integer,
                    {entrepreneur.CreatedAt}, {entrepreneur.UpdatedAt}, {entrepreneur.IsDeleted},
                    {entrepreneur.DeletedAt}::timestamptz)")
                .ToListAsync();

            return updated.FirstOrDefault();
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var result = await _context.Database
                .SqlQuery<bool>($"SELECT soft_delete_entrepreneur({id}) AS \"Value\"")
                .ToListAsync();

            return result.FirstOrDefault();
        }
    }
}
