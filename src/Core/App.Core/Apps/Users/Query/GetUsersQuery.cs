using App.Common.Interfaces;
using App.Common.Models;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Apps.Users.Query
{
    public sealed class GetUsersQuery : IRequest<IEnumerable<string>>
    {
        public PageFilterDto PageFilter { get; set; }
    }

    public sealed class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, IEnumerable<string>>
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IAppMasterDbContext _appMasterDbContext;

        public GetUsersQueryHandler(IDapperContext dapperContext, ICurrentUserService currentUserService, IAppMasterDbContext appMasterDbContext)
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
            _appMasterDbContext = appMasterDbContext;
        }

        public async Task<IEnumerable<string>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            var test11 = _appMasterDbContext.GenerateCreateScript();
            var vvv = _currentUserService.UserId;
            //var test = _appMasterDbContext.portal_users;

            using var dbConnection = _dapperContext.CreateMasterConnection();

            return await Task.FromResult(new List<string>
            {
                "Helllo",
                "From",
                "MediatR"
            });
        }
    }
}
