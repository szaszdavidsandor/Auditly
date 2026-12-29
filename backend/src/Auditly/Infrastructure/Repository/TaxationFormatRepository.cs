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
    public class TaxationFormatRepository : RepositoryBase, ITaxationFormatRepository
    {
        public TaxationFormatRepository(ConnectionDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<TaxationFormat>> GetAllAsync()
        {
            return await _context.TaxationFormats
                .FromSql($"SELECT * FROM get_all_taxation_formats()")
                .ToListAsync();
        }

        public async Task<TaxationFormat?> GetByIdAsync(int id)
        {
            var result = await _context.TaxationFormats
                .FromSql($"SELECT * FROM get_taxation_format_by_id({id})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<TaxationFormat?> GetByNameAsync(string name)
        {
            var result = await _context.TaxationFormats
                .FromSql($"SELECT * FROM get_taxation_format_by_name({name})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<TaxationFormat?> AddAsync(TaxationFormat taxationFormat)
        {
            var created = await _context.TaxationFormats
                .FromSql($@"SELECT * FROM add_taxation_format(
                    {taxationFormat.Name}, {taxationFormat.Description})")
                .ToListAsync();

            return created.FirstOrDefault();
        }

        public async Task<TaxationFormat?> UpdateAsync(TaxationFormat taxationFormat)
        {
            var updated = await _context.TaxationFormats
                .FromSql($@"SELECT * FROM update_taxation_format(
                    {taxationFormat.Id}, {taxationFormat.Name}, {taxationFormat.Description})")
                .ToListAsync();

            return updated.FirstOrDefault();
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var result = await _context.Database
                .SqlQuery<bool>($"SELECT soft_delete_taxation_format({id}) AS \"Value\"")
                .ToListAsync();

            return result.FirstOrDefault();
        }
    }
}
