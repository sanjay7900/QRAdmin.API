using Microsoft.EntityFrameworkCore;
using QRAdmin.Data.Contexts;
using QRAdmin.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QRAdmin.Data.GenericRepository
{
    internal class GenericRepository<T> : IGenericRepository<T> where T : class 
    {
        private QRDbContext _QRDBContext;
        private readonly DbSet<T> _dbSet;   
        public GenericRepository(QRDbContext qRDBContext)
        {
            _QRDBContext = qRDBContext;
            _dbSet = _QRDBContext.Set<T>(); 

        }
        public async Task<T?> GetByIdAsync(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public IQueryable<T> Query()
        {
            return _dbSet.AsQueryable();
        }
    }
}
