using App.Common.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Apps.DatabaseMigrations.Query
{
    public sealed class GetOrgDatabaseMigrationsQuery : IRequest<IEnumerable<string>>
    {
    }

    public sealed class GetOrgDatabaseMigrationsQueryHandler : IRequestHandler<GetOrgDatabaseMigrationsQuery, IEnumerable<string>>
    {
        private readonly IAppOrganizationDbContext _appOrganizationDbContext;

        public GetOrgDatabaseMigrationsQueryHandler(IAppOrganizationDbContext appOrganizationDbContext)
        {
            _appOrganizationDbContext = appOrganizationDbContext;
        }

        public async Task<IEnumerable<string>> Handle(GetOrgDatabaseMigrationsQuery request, CancellationToken cancellationToken)
        {
            var result = _appOrganizationDbContext.GetMigrations();
            return await Task.FromResult(result);
        }
    }
}
