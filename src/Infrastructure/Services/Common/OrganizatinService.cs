using App.Common.Constants;
using App.Common.Interfaces;
using App.Core.Models.Common;
using Dapper;
using System.Data;

namespace Infrastructure.Services.Common
{
    internal class OrganizatinService : IOrganizatinService
    {
        private readonly int _OrganizationId;

        public OrganizatinService
        (
            IDapperContext dapperContext,
            ICurrentUserService currentUserService
        )
        {
            _OrganizationId = GetOrganizationId(dapperContext, currentUserService);
        }

        public int OrganizationId
        {
            get
            {
                return _OrganizationId;
            }
        }

        private static int GetOrganizationId
        (
            IDapperContext dapperContext,
            ICurrentUserService currentUserService
        )
        {
            if (currentUserService.OrganizationId > 0)
                return currentUserService.OrganizationId;

            var organizationId = 1;

            if (string.IsNullOrWhiteSpace(currentUserService.SubDomain))
                return organizationId;

            var dbParams = new
            {
                BusinessName = currentUserService.SubDomain
            };

            using var connection = dapperContext.CreateMasterConnection();

            var obj = connection.QueryFirstOrDefault<OrgDetailDto>
            (
                DapperMasterConstants.usp_admGetOrganizationsDetailByBusinessName,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (obj != null)
                organizationId = obj.OrganizationId;

            return organizationId;
        }
    }
}
