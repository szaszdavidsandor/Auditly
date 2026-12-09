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
    public class UserRepository : IUserRepository
    {
        private readonly ConnectionDbContext _context;
        private readonly DbSet<User> _dbSet;

        public UserRepository(ConnectionDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<User>();
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var user = await _dbSet.FirstOrDefaultAsync(u => u.Email == email);

            return user;
        }

        public async Task<User?> AddAsync(User user)
        {
            await _dbSet.AddAsync(user);
            await _context.SaveChangesAsync();

            var response = await _dbSet.FindAsync(user.Id);

            return response;
        }

        public async Task<User?> UpdateAsync(User user)
        {
            await _dbSet.FindAsync(user.Id);

            _dbSet.Update(user);
            await _context.SaveChangesAsync();

            var response = await _dbSet.FindAsync(user.Id);

            return response;
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var user = await _dbSet.FindAsync(id);

            user!.IsDeleted = true;
            user.DeletedAt = DateTime.UtcNow;

            _dbSet.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}