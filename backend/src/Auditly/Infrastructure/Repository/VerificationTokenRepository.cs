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
    public class VerificationTokenRepository : RepositoryBase, IVerificationTokenRepository
    {
        public VerificationTokenRepository(ConnectionDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<VerificationToken>> GetAllAsync()
        {
            return await _context.VerificationTokens
                .FromSql($"SELECT * FROM get_all_verification_tokens()")
                .ToListAsync();
        }

        public async Task<VerificationToken?> GetByIdAsync(int id)
        {
            var result = await _context.VerificationTokens
                .FromSql($"SELECT * FROM get_verification_token_by_id({id})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<VerificationToken?> GetByTokenAsync(string token)
        {
            var result = await _context.VerificationTokens
                .FromSql($"SELECT * FROM get_verification_token_by_token({token})")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<VerificationToken>> GetByUserIdAsync(int userId)
        {
            return await _context.VerificationTokens
                .FromSql($"SELECT * FROM get_verification_tokens_by_user_id({userId})")
                .ToListAsync();
        }

        public async Task<VerificationToken?> AddAsync(VerificationToken verificationToken)
        {
            var type = verificationToken.Type.ToString();

            var created = await _context.VerificationTokens
                .FromSql($@"SELECT * FROM add_verification_token(
                    {verificationToken.Token}, {type}, {verificationToken.ExpiresAt}, {verificationToken.UserId})")
                .ToListAsync();

            return created.FirstOrDefault();
        }

        public async Task<VerificationToken?> UpdateAsync(VerificationToken verificationToken)
        {
            var type = verificationToken.Type.ToString();

            var updated = await _context.VerificationTokens
                .FromSql($@"SELECT * FROM update_verification_token(
                    {verificationToken.Id}, {type}, {verificationToken.ExpiresAt}, {verificationToken.IsUsed})")
                .ToListAsync();

            return updated.FirstOrDefault();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var result = await _context.Database
                .SqlQuery<bool>($"SELECT delete_verification_token({id}) AS \"Value\"")
                .ToListAsync();

            return result.FirstOrDefault();
        }
    }
}
