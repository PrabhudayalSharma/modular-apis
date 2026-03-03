using App.Common.Interfaces;
using System.Data;
using System.Data.SqlClient;

namespace Infrastructure.Services.Common
{
    internal sealed class DapperContext : IDapperContext
    {
        private readonly IConnectionStringFactory _connectionStringFactory;

        public DapperContext(IConnectionStringFactory connectionStringFactory)
        {
            _connectionStringFactory = connectionStringFactory;
        }

        public IDbConnection CreateMasterConnection()
        {
            return new SqlConnection(_connectionStringFactory.GetMasterConnectionString());
        }

        public IDbConnection CreateOrganizationConnection()
        {
            return new SqlConnection(_connectionStringFactory.GetOrganizationConnectionString());
        }

        public IDbConnection CreateOrganizationConnectionByOrganizationId(int organizationId)
        {
            return new SqlConnection(_connectionStringFactory.GetConnectionStringByOrganizationId(organizationId));
        }

        public IDbConnection CreateOrganizationConnectionByBusinessName(string businessName)
        {
            return new SqlConnection(_connectionStringFactory.GetConnectionStringByBusinessName(businessName));
        }
    }
}
