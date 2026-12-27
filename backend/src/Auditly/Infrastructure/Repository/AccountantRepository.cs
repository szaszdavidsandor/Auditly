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
    public class AccountantRepository : RepositoryBase, IAccountantRepository
    {
        public AccountantRepository(ConnectionDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Accountant>> GetAllAsync()
        {
            return await _context.Accountants
                .FromSql($"SELECT * FROM get_all_accountants()")
                .ToListAsync();
        }

        public async Task<Accountant?> GetByIdAsync(int id)
        {
            var result = await _context.Accountants
                .FromSql($"SELECT * FROM get_accountant_by_id({id})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<Accountant?> GetByRegistrationNumberAsync(string registrationNumber)
        {
            var result = await _context.Accountants
                .FromSql($"SELECT * FROM get_accountant_by_registration_number({registrationNumber})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<Accountant?> GetByCompanyNameAsync(string companyName)
        {
            var result = await _context.Accountants
                .FromSql($"SELECT * FROM get_accountant_by_company_name({companyName})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<Accountant?> AddAsync(Accountant accountant)
        {
            var created = await _context.Accountants
                .FromSql($@"SELECT * FROM add_accountant(
                    {accountant.UserId}, {accountant.CompanyName}, {accountant.RegistrationNumber},
                    {accountant.SpecializationId}::integer)")
                .ToListAsync();

            return created.FirstOrDefault();
        }

        public async Task<Accountant?> UpdateAsync(Accountant accountant)
        {
            var updated = await _context.Accountants
                .FromSql($@"SELECT * FROM update_accountant(
                    {accountant.Id}, {accountant.UserId}, {accountant.CompanyName}, {accountant.RegistrationNumber},
                    {accountant.SpecializationId}::integer)")
                .ToListAsync();

            return updated.FirstOrDefault();
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var result = await _context.Database
                .SqlQuery<bool>($"SELECT soft_delete_accountant({id}) AS \"Value\"")
                .ToListAsync();

            return result.FirstOrDefault();
        }
    }
}
