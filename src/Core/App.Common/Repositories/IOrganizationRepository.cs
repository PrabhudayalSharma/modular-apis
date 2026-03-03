namespace App.Common.Repositories
{
    public interface IOrganizationRepository<T> : IAsyncRepository<T>
        where T : class
    {
    }
}
