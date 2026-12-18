using Application.Exceptions;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class TransactionManager : ITransactionManager
    {
        private readonly ConnectionDbContext _context;
        private IDbContextTransaction? _transaction;

        public TransactionManager(ConnectionDbContext context)
        {
            _context = context;
        }

        public async Task BeginAsync()
        {
            if (_transaction is not null)
                throw GlobalExceptionHandler.ThrowInvalidOperation();

            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            if (_transaction is null)
                throw GlobalExceptionHandler.ThrowNotFound();

            try
            {
                await _transaction.CommitAsync();
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackAsync()
        {
            if (_transaction is null)
                return;

            try
            {
                await _transaction.RollbackAsync();
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;

                _context.ChangeTracker.Clear();
            }
        }
    }
}
