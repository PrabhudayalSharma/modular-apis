using App.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace App.Common.Repositories
{
    public interface IAsyncRepository<T>
        where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<IReadOnlyList<T>> ListAllAsync();
        Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec);
        Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>> criteria);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> criteria);
        Task<T> AddAsync(T entity, bool isCallSaveChanges = true);
        Task UpdateAsync(T entity, bool isCallSaveChanges = true);
        Task DeleteAsync(T entity, bool isCallSaveChanges = true);
        Task<int> CountAsync(ISpecification<T> spec);
        Task<int> CountAsync(Expression<Func<T, bool>> criteria);
    }
}
