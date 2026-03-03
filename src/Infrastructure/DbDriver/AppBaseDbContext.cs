using App.Common.Interfaces;
using App.Core.Helpers;
using App.Core.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.DbDriver
{
    public abstract class AppBaseDbContext : DbContext, IAppBaseDbContext
    {
        private readonly ICurrentUserService _currentUserService;

        public AppBaseDbContext(DbContextOptions dbContextOptions, ICurrentUserService currentUserService)
            : base(dbContextOptions)
        {
            _currentUserService = currentUserService;
        }

        #region Utility methods
        public virtual string GenerateCreateScript()
        {
            return Database.GenerateCreateScript();
        }

        public virtual IEnumerable<string> GetMigrations()
        {
            return Database.GetMigrations();
        }

        public virtual string GenerateScript(string fromMigration = null, string toMigration = null)
        {
            return this.GetService<IMigrator>()
                  .GenerateScript(fromMigration, toMigration);
        }

        public virtual IDbContextTransaction BeginTransaction()
        {
            return Database.BeginTransaction();
        }
        #endregion

        #region Overriding the methods
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Change if needed
            UpdateDeleteBehavior(builder, DeleteBehavior.NoAction);

            // Applying global filter
            ConfigureHasQueryFilter(builder);

            base.OnModelCreating(builder);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var columnDifferences = DbContextHelper.GetColumnDifferences(this)
           .ToList();

            DbContextHelper.UpdateAuditableEntityProperties(this, _currentUserService);

            var result = await base.SaveChangesAsync(cancellationToken);

            PerformPostSaveAuditLog(columnDifferences);

            return result;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.LogTo(Console.WriteLine);

        public abstract void ConfigureHasQueryFilter(ModelBuilder builder);

        public abstract void PerformPostSaveAuditLog(List<PropertyDifferenceDto> properties);

        private static void UpdateDeleteBehavior(ModelBuilder builder, DeleteBehavior deleteBehavior)
        {
            var cascadeForeignKeys = builder.Model.GetEntityTypes()
                    .SelectMany(t => t.GetForeignKeys())
                    .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            foreach (var foreignKey in cascadeForeignKeys)
                foreignKey.DeleteBehavior = deleteBehavior;
        }
        #endregion
    }
}
