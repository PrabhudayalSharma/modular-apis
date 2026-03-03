namespace App.Common.Interfaces
{
    public interface ISecurityHashService
    {
        string HashPassword(string password, string saltText);
    }
}
