namespace App.Common.Repositories
{
    public interface IMasterRepository<T> : IAsyncRepository<T>
        where T : class
    {
    }
}
