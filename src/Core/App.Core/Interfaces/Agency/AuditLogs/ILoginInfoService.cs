using App.Common.Models;
using App.Core.Models.Agency.AuditLog;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency.AuditLogs
{
    public interface ILoginInfoService
    {
        Task<AppResponse<LoginInfoDto>> AddLoginInfo(LoginInfoDto model);
        Task<AppResponse<LoginInfoDto>> UpdateLoginInfo(LoginInfoDto model);
    }
}
