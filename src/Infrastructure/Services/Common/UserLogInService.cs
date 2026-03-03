using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using Dapper;
using System.Data;
using System.Threading.Tasks;

namespace Infrastructure.Services.Common
{
    [TransientService]
    public class UserLogInService : IUserLogInService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        public UserLogInService(IDapperContext dapperContext, ICurrentUserService currentUserService)
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
        }
        public async Task<AppResponse> AddUpdateUserLogin(UserLoginDto userLogin)
        {
            var dbParams = new
            {
                RoleId = userLogin.RoleId,
                MemberId = userLogin.MemberId,
                FirstName = userLogin.FirstName,
                LastName = userLogin.LastName,
                MobileNo = userLogin.MobileNo,
                OrganizationId = userLogin.OrganizationId,
                Email = userLogin.Email,
                Password = userLogin.Password,
                UserTimeZone = userLogin.UserTimeZone,
                UserId = userLogin.UserId,
                loginUserId = userLogin.loginUserId,
            };

            using var connection = _dapperContext.CreateOrganizationConnectionByOrganizationId(userLogin.OrganizationId);

            var restult = (
               await connection.QueryFirstOrDefaultAsync<AppResponse>
               (
                   DapperConstants.usp_admSaveUserLoginInfo,
                   dbParams,
                   commandType: CommandType.StoredProcedure,
                   commandTimeout: 120
               )
           );
            //return AppResponse.Response((restult.StatusCode==200), restult.Message , (restult.StatusCode == 200? HttpStatusCodes.OK :HttpStatusCodes.InternalServerError));
            return AppResponse.Response(restult.IsSuccess, restult.Message, (restult.IsSuccess == true ? HttpStatusCodes.OK : HttpStatusCodes.InternalServerError));

        }

        public async Task<AppResponse<UserCredentialDto>> GetUserLogin(string Email, int organizationId)
        {

            using var connection = _dapperContext.CreateOrganizationConnectionByOrganizationId(organizationId);

            var dbParams = new
            {
                email = Email,
                is_password = true
            };
            var result = (
                await connection.QueryFirstOrDefaultAsync<UserCredentialDto>
                (
                    DapperConstants.usr_GetUserDetails,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );
            return AppResponse.Success(result, $"Organization request {CommonMessageTemplates.Found}", HttpStatusCodes.OK);
        }
    }
}
