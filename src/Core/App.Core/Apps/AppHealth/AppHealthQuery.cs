using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Apps.AppHealth
{
    public sealed class AppHealthQuery : IRequest<bool>
    {
    }

    public sealed class AppHealthQueryHandler : IRequestHandler<AppHealthQuery, bool>
    {
        public async Task<bool> Handle(AppHealthQuery request, CancellationToken cancellationToken)
        {
            return await Task.FromResult(true);
        }
    }
}
