using App.Common.Interfaces;
using App.Core.Apps.DatabaseMigrations.Models;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Apps.DatabaseMigrations.Query
{
    public sealed class GenerateMigrationScriptQuery : IRequest<string>
    {
        public MigrationRangeDto MigrationRange { get; set; }
    }

    public sealed class GenerateMigrationScriptQueryHandler : IRequestHandler<GenerateMigrationScriptQuery, string>
    {
        private readonly IAppMasterDbContext _masterDbContext;

        public GenerateMigrationScriptQueryHandler(IAppMasterDbContext masterDbContext)
        {
            _masterDbContext = masterDbContext;
        }

        public async Task<string> Handle(GenerateMigrationScriptQuery request, CancellationToken cancellationToken)
        {
            var result = _masterDbContext.GenerateScript(request.MigrationRange.FromMigration, request.MigrationRange.ToMigration);
            return await Task.FromResult(result);
        }
    }
}
