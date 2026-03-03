using App.Common.Interfaces;
using App.Common.Repositories;

namespace Infrastructure.Repositories
{
    internal class EfMasterRepository<T> : EfBaseRepository<T>, IMasterRepository<T>
        where T : class
    {
        public EfMasterRepository(IAppMasterDbContext appMasterDbContext)
            : base(appMasterDbContext) { }
    }
}
