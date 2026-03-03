using App.Common.Constants;
using App.Common.Interfaces;
using App.Core.Models.SuperAdmin;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace Infrastructure.Services.Common
{
    public sealed class ConnectionStringFactory : IConnectionStringFactory
    {
        private readonly string _masterConnectionString;
        private readonly string _organizationConnectionString;
        private readonly ICurrentUserService _currentUserService;
        private readonly ICryptoManager _cryptoManager;

        public ConnectionStringFactory
        (
            IConfiguration configuration,
            ICurrentUserService currentUserService,
            ICryptoManager cryptoManager
        )
        {
            _masterConnectionString = configuration
                .GetConnectionString("MasterConnection");

            _organizationConnectionString = configuration
                .GetConnectionString("OrganizationConnection");

            _currentUserService = currentUserService;
            _cryptoManager = cryptoManager;
        }

        public string GetMasterConnectionString()
        {
            return _masterConnectionString;
        }

        public string GetOrganizationConnectionString()
        {
            var organizationConnectionString = _organizationConnectionString;

            var organizationId = _currentUserService.OrganizationId;

            if (organizationId > 0)
                return GetConnectionStringByOrganizationId(organizationId);

            if (!string.IsNullOrWhiteSpace(_currentUserService.SubDomain))
                return GetConnectionStringByBusinessName(_currentUserService.SubDomain);

            return organizationConnectionString;
        }

        public string GetConnectionStringByOrganizationId(int organizationId)
        {
            var connection = new SqlConnection(_masterConnectionString);

            var dbParams = new
            {
                OrganizationsDetailId = organizationId
            };

            var obj = connection.QueryFirstOrDefault<DatabaseDto>
            (
                DapperMasterConstants.usp_GetDatabaseDetailsByOrganizationId,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (obj != null)
                return GetUpdatedConnectionString(_organizationConnectionString, obj.ServerName, obj.DatabaseName, obj.UserName, obj.Password);

            return _organizationConnectionString;
        }

        public string GetConnectionStringByBusinessName(string businessName)
        {
            var connection = new SqlConnection(_masterConnectionString);

            var dbParams = new
            {
                BusinessName = businessName
            };

            var obj = connection.QueryFirstOrDefault<DatabaseDto>
            (
                DapperMasterConstants.usp_GetDatabaseDetailsByBusinessName,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (obj != null)
                return GetUpdatedConnectionString(_organizationConnectionString, obj.ServerName, obj.DatabaseName, obj.UserName, obj.Password);

            return _organizationConnectionString;
        }

        private static string GetUpdatedConnectionString
        (
            string baseConnectionString,
            string serverName,
            string databaseName,
            string databaseUserName,
            string databaseUserPassword
        )
        {
            if (string.IsNullOrWhiteSpace(serverName)
                || string.IsNullOrWhiteSpace(databaseName)
                || string.IsNullOrWhiteSpace(databaseUserName)
                || string.IsNullOrWhiteSpace(databaseUserPassword))
                return baseConnectionString;

            var connectionBuilder = new DbConnectionStringBuilder
            {
                ConnectionString = baseConnectionString
            };

            connectionBuilder.Add("Server", serverName);
            connectionBuilder.Add("Database", databaseName);
            connectionBuilder.Add("User Id", databaseUserName);
            connectionBuilder.Add("Password", databaseUserPassword);

            return connectionBuilder.ConnectionString;
        }
    }
}
