using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace App.Common.Interfaces
{
    public interface IAppBaseDbContext
    {
        #region DbContext releated functions
        DbSet<TEntity> Set<TEntity>()
            where TEntity : class;

        int SaveChanges();

        int SaveChanges(bool acceptAllChangesOnSuccess);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken));
        #endregion

        #region Utility methods
        string GenerateCreateScript();
        IEnumerable<string> GetMigrations();
        string GenerateScript(string fromMigration = null, string toMigration = null);
        IDbContextTransaction BeginTransaction();
        #endregion
    }
}
