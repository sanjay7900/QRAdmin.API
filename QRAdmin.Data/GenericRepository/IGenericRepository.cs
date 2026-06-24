using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QRAdmin.Data.GenericRepository
{
    internal interface IGenericRepository<T> 
    {
        Task<T?> GetByIdAsync(object id);

        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);

        IQueryable<T> Query();

    }
}
