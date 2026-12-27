using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repository
{
    public abstract class RepositoryBase
    {
        protected readonly ConnectionDbContext _context;
        //protected readonly DbSet<TEntity> _dbSet;

        protected RepositoryBase(ConnectionDbContext context)
        {
            _context = context;
            //_dbSet = _context.Set<TEntity>();
        }
    }
}
