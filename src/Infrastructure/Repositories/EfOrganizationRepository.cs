using App.Common.Interfaces;
using App.Common.Repositories;

namespace Infrastructure.Repositories
{
    internal class EfOrganizationRepository<T> : EfBaseRepository<T>, IOrganizationRepository<T>
        where T : class
    {
        public EfOrganizationRepository(IAppOrganizationDbContext appOrganizationDbContext)
            : base(appOrganizationDbContext) { }
    }
}
