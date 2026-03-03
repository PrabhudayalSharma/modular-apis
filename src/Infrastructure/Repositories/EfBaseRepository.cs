using App.Common.Interfaces;
using App.Common.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    internal class EfBaseRepository<T> : IAsyncRepository<T>
        where T : class
    {
        protected readonly IAppBaseDbContext _appBaseDbContext;

        public EfBaseRepository(IAppBaseDbContext appBaseDbContext)
        {
            _appBaseDbContext = appBaseDbContext;
        }

        public virtual async Task<T> GetByIdAsync(int id)
        {
            return await _appBaseDbContext.Set<T>().FindAsync(id);
        }

        public virtual async Task<IReadOnlyList<T>> ListAllAsync()
        {
            return await _appBaseDbContext.Set<T>().ToListAsync();
        }

        public virtual async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec)
        {
            return await ApplySpecification(spec).ToListAsync();
        }

        public virtual async Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>> criteria)
        {
            return await _appBaseDbContext.Set<T>().Where(criteria).ToListAsync();
        }

        public virtual async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> criteria)
        {
            return await _appBaseDbContext.Set<T>().FirstOrDefaultAsync(criteria);
        }

        public virtual async Task<int> CountAsync(ISpecification<T> spec)
        {
            return await ApplySpecification(spec).CountAsync();
        }

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>> criteria)
        {
            return await _appBaseDbContext.Set<T>().CountAsync(criteria);
        }

        public virtual async Task<T> AddAsync(T entity, bool isCallSaveChanges = true)
        {
            _appBaseDbContext.Set<T>().Add(entity);

            if (isCallSaveChanges)
                await _appBaseDbContext.SaveChangesAsync();

            return entity;
        }

        public virtual async Task UpdateAsync(T entity, bool isCallSaveChanges = true)
        {
            var entry = (_appBaseDbContext as DbContext)?.Entry(entity);

            if (entry != null)
                entry.State = EntityState.Modified;

            if (isCallSaveChanges)
                await _appBaseDbContext.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(T entity, bool isCallSaveChanges = true)
        {
            _appBaseDbContext.Set<T>().Remove(entity);

            if (isCallSaveChanges)
                await _appBaseDbContext.SaveChangesAsync();
        }

        private IQueryable<T> ApplySpecification(ISpecification<T> spec)
        {
            return SpecificationEvaluator<T>
                .GetQuery(_appBaseDbContext.Set<T>().AsQueryable(), spec);
        }
    }
}
