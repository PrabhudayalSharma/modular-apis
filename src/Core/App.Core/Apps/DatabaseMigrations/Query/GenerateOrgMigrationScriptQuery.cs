using App.Common.Interfaces;
using App.Core.Apps.DatabaseMigrations.Models;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Apps.DatabaseMigrations.Query
{
    public sealed class GenerateOrgMigrationScriptQuery : IRequest<string>
    {
        public MigrationRangeDto MigrationRange { get; set; }
    }

    public sealed class GenerateOrgMigrationScriptQueryHandler : IRequestHandler<GenerateOrgMigrationScriptQuery, string>
    {
        private readonly IAppOrganizationDbContext _appOrganizationDbContext;

        public GenerateOrgMigrationScriptQueryHandler(IAppOrganizationDbContext appOrganizationDbContext)
        {
            _appOrganizationDbContext = appOrganizationDbContext;
        }

        public async Task<string> Handle(GenerateOrgMigrationScriptQuery request, CancellationToken cancellationToken)
        {
            var result = _appOrganizationDbContext.GenerateScript(request.MigrationRange.FromMigration, request.MigrationRange.ToMigration);
            return await Task.FromResult(result);
        }
    }
}
