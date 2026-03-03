namespace App.Common.Interfaces
{
    public interface IConnectionStringFactory
    {
        string GetMasterConnectionString();
        string GetOrganizationConnectionString();
        string GetConnectionStringByOrganizationId(int organizationId);
        string GetConnectionStringByBusinessName(string businessName);
    }
}
