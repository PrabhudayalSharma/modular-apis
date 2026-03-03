using App.Common.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Apps.DatabaseMigrations.Query
{
    public sealed class GetDatabaseMigrationsQuery : IRequest<IEnumerable<string>>
    {
    }

    public sealed class GetDatabaseMigrationsQueryHandler : IRequestHandler<GetDatabaseMigrationsQuery, IEnumerable<string>>
    {
        private readonly IAppMasterDbContext _masterDbContext;

        public GetDatabaseMigrationsQueryHandler(IAppMasterDbContext masterDbContext)
        {
            _masterDbContext = masterDbContext;
        }

        public async Task<IEnumerable<string>> Handle(GetDatabaseMigrationsQuery request, CancellationToken cancellationToken)
        {
            var result = _masterDbContext.GetMigrations();
            return await Task.FromResult(result);
        }
    }
}
