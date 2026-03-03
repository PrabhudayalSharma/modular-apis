using App.Common.Interfaces;
using App.Core.Extensions;
using App.Core.Models.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace App.Core.Helpers
{
    public static class DbContextHelper
    {
        public static IEnumerable<PropertyDifferenceDto> GetColumnDifferences<TDbContext>(TDbContext dbContext)
            where TDbContext : DbContext
        {

            foreach (var entry in dbContext.ChangeTracker.Entries())
            {

                if (entry.State == EntityState.Added)
                    foreach (var item in entry.GetColumnDifferences())
                        yield return item;


                if (entry.State == EntityState.Modified)
                    foreach (var item in entry.GetColumnDifferences())
                        yield return item;


                if (entry.State == EntityState.Deleted)
                {
                    (string tableName, int? tablePrimaryKeyId, int? tableClientId) = entry.GetTableNameAndPrimaryKeyId();

                    yield return new PropertyDifferenceDto
                    {
                        TablePkId = tablePrimaryKeyId,
                        TableName = tableName,
                        Mode = EntityState.Deleted.ToString(),
                        HistBatchId = Guid.NewGuid().ToString(),
                    };
                }
            }
        }

        public static void UpdateAuditableEntityProperties<TDbContext>(TDbContext dbContext, ICurrentUserService currentUserService)
        where TDbContext : DbContext
        {
            foreach (var entry in dbContext.ChangeTracker.Entries<AuditableEntity>())
            {
                var entity = entry.Entity;

                switch (entry.State)
                {
                    case EntityState.Added:
                        entity.CreatedBy = currentUserService.UserId;
                        entity.CreatedOn = DateTime.Now;
                        entity.CreatedIpAddress = currentUserService.IpAddress ?? "127.0.0.1";
                        break;

                    case EntityState.Modified:
                        entry.Property(x => x.CreatedBy).IsModified = false;
                        entry.Property(x => x.CreatedOn).IsModified = false;
                        entry.Property(x => x.CreatedIpAddress).IsModified = false;
                        entity.LastModifiedBy = currentUserService.UserId;
                        entity.LastModifiedOn = DateTime.Now;
                        entity.LastModifiedIpAddress = currentUserService.IpAddress;
                        entry.Property(x => x.IsDeleted).IsModified = false;
                        entry.Property(x => x.DeletedBy).IsModified = false;
                        entry.Property(x => x.DeletedOn).IsModified = false;
                        entry.Property(x => x.DeletedIpAddress).IsModified = false;
                        break;

                    case EntityState.Deleted:
                        // https://www.ryansouthgate.com/2019/01/07/entity-framework-core-soft-delete/
                        // Set the entity to unchanged (if we mark the whole entity as Modified, every field gets sent to Db as an update)
                        entry.State = EntityState.Unchanged;

                        // Only update the IsDeleted flag - only this will get sent to the Db
                        entry.Property(x => x.CreatedBy).IsModified = false;
                        entry.Property(x => x.CreatedOn).IsModified = false;
                        entry.Property(x => x.CreatedIpAddress).IsModified = false;
                        entry.Property(x => x.LastModifiedBy).IsModified = false;
                        entry.Property(x => x.LastModifiedOn).IsModified = false;
                        entry.Property(x => x.LastModifiedIpAddress).IsModified = false;
                        entity.IsActive = false;
                        entity.IsDeleted = true;
                        entity.DeletedBy = currentUserService.UserId;
                        entity.DeletedOn = DateTime.Now;
                        entity.DeletedIpAddress = currentUserService.IpAddress;
                        break;
                }
            }
        }
    }
}
