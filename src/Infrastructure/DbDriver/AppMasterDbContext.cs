using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Helpers;
using App.Core.Models.Common;
using Dapper;
using Domain.Entities.SuperAdmin;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Infrastructure.DbDriver
{
    internal sealed class AppMasterDbContext : AppBaseDbContext, IAppMasterDbContext
    {
        private readonly ICurrentUserService _currentUserService;

        public AppMasterDbContext(DbContextOptions<AppMasterDbContext> dbContextOptions, ICurrentUserService currentUserService)
            : base(dbContextOptions, currentUserService)
        {
            _currentUserService = currentUserService;
        }

        #region Entities
        public DbSet<AuditLogColumn> AuditLogColumns { get; set; }
        public DbSet<AuditLogs> AuditLogs { get; set; }
        public DbSet<AuditLogTable> AuditLogTables { get; set; }
        public DbSet<ClinicNotes> ClinicNotes { get; set; }
        public DbSet<ErrorLogs> ErrorLogs { get; set; }
        public DbSet<LoginInfo> LoginInfos { get; set; }
        public DbSet<MasterCity> MasterCitys { get; set; }
        public DbSet<MasterCountries> MasterCountries { get; set; }
        public DbSet<MasterState> MasterStates { get; set; }
        public DbSet<MasterTimeZone> MasterTimeZones { get; set; }
        public DbSet<OrganizationDatabaseDetail> OrganizationDatabaseDetails { get; set; }
        public DbSet<OrganizationRequest> OrganizationRequests { get; set; }
        public DbSet<Organizations> Organizations { get; set; }
        public DbSet<OrganizationsDetail> OrganizationsDetails { get; set; }
        public DbSet<SitePreference> SitePreferences { get; set; }
        public DbSet<SuperAdmin> SuperAdmins { get; set; }
        public DbSet<UpdateHistory> UpdateHistorys { get; set; }

        public DbSet<MasterFAQs> MasterFAQs { get; set; }
        #endregion

        #region Implementing abstract class
        public override void PerformPostSaveAuditLog(List<PropertyDifferenceDto> properties)
        {
            var data = XmlSerializerHelper.GetXmlString(properties);
            string lastSegment = "";
            using var connection = new SqlConnection(Database.GetConnectionString());
            if (!String.IsNullOrEmpty(_currentUserService.OriginUrl))
            {
                Uri uri = new Uri(_currentUserService.OriginUrl);

                string[] segments = uri.Segments;

                lastSegment = segments[segments.Length - 1].TrimEnd('/');
            }


            var dbParams = new
            {
                user_id = _currentUserService.UserId,
                ip_address = _currentUserService.IpAddress,
                screen_name = lastSegment,
                xml_data = data
            };

            var result = connection.QueryFirstOrDefault<AppResponse>
            (
                DapperMasterConstants.usp_admPerformAuditLog,
                dbParams,
                commandType: CommandType.StoredProcedure
            );
        }

        public override void ConfigureHasQueryFilter(ModelBuilder builder)
        {
            builder.Entity<AuditLogColumn>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<AuditLogs>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<AuditLogTable>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClinicNotes>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<LoginInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterCity>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterCountries>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterState>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterTimeZone>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrganizationDatabaseDetail>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrganizationRequest>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Organizations>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrganizationsDetail>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SitePreference>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SuperAdmin>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<UpdateHistory>().HasQueryFilter(p => !p.IsDeleted);
        }
        #endregion
    }
}
