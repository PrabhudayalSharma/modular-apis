using App.Common.Models;
using System.Threading.Tasks;

namespace App.Common.Interfaces
{
    public interface IUserLogInService
    {
        Task<AppResponse> AddUpdateUserLogin(UserLoginDto userLogin);
        Task<AppResponse<UserCredentialDto>> GetUserLogin(string email, int organizationId);
    }
}
