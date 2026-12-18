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
        private readonly DbSet<Entrepreneur> _dbSet;

        public EntrepreneurRepository(ConnectionDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<Entrepreneur>();
        }

        public async Task<IEnumerable<Entrepreneur>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<Entrepreneur?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<Entrepreneur?> GetByTaxNumberAsync(string taxNumber)
        {
            var entrepreneur = await _dbSet.FirstOrDefaultAsync(u => u.TaxNumber == taxNumber);

            return entrepreneur;
        }

        public async Task<Entrepreneur?> GetByCompanyNameAsync(string companyName)
        {
            var entrepreneur = await _dbSet.FirstOrDefaultAsync(e => e.CompanyName == companyName);

            return entrepreneur;
        }

        public async Task<Entrepreneur?> AddAsync(Entrepreneur entrepreneur)
        {
            await _dbSet.AddAsync(entrepreneur);
            await _context.SaveChangesAsync();

            var response = await _dbSet.FindAsync(entrepreneur.Id);

            return response;
        }

        public async Task<Entrepreneur?> UpdateAsync(Entrepreneur entrepreneur)
        {
            await _dbSet.FindAsync(entrepreneur.Id);

            _dbSet.Update(entrepreneur);
            await _context.SaveChangesAsync();

            var response = await _dbSet.FindAsync(entrepreneur.Id);

            return response;
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var entrepreneur = await _dbSet.FindAsync(id);

            entrepreneur!.IsDeleted = true;
            entrepreneur.DeletedAt = DateTime.UtcNow;

            _dbSet.Update(entrepreneur);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
