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
        //private readonly DbSet<User> _dbSet;

        public UserRepository(ConnectionDbContext context)
        {
            _context = context;
            //_dbSet = _context.Set<User>();
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users
                .FromSql($"SELECT * FROM get_all_users()")
                .ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            var result = await _context.Users
                .FromSql($"SELECT * FROM get_user_by_id({id})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var result = await _context.Users
                .FromSql($"SELECT * FROM get_user_by_email({email})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<User?> AddAsync(User user)
        {
            var role = user.Role.ToString();

            var created = await _context.Users
                .FromSql($@"SELECT * FROM add_user(
                    {user.FullName}, {user.Email}, {user.PasswordHash}, {user.PasswordSalt}, {role},
                    {user.LocationId}::integer, {user.SpecializationId}::integer,
                    {user.IsDeleted}, {user.CreatedAt}, {user.UpdatedAt}, {user.DeletedAt}::timestamptz)")
                .ToListAsync();

            return created.FirstOrDefault();
        }

        public async Task<User?> UpdateAsync(User user)
        {
            var role = user.Role.ToString();

            var updated = await _context.Users
                .FromSql($@"SELECT * FROM update_user(
                    {user.Id}, {user.FullName}, {user.Email}, {user.PasswordHash}, {user.PasswordSalt}, {role},
                    {user.LocationId}::integer, {user.SpecializationId}::integer,
                    {user.IsDeleted}, {user.CreatedAt}, {user.UpdatedAt}, {user.DeletedAt}::timestamptz)")
                .ToListAsync();

            return updated.FirstOrDefault();
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var result = await _context.Database
                .SqlQuery<bool>($"SELECT soft_delete_user({id}) AS \"Value\"")
                .ToListAsync();

            return result.FirstOrDefault();
        }
    }
}