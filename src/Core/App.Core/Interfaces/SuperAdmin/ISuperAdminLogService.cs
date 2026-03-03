using App.Common.Models;
using App.Core.Models.Agency.AuditLog;
using System.Threading.Tasks;

namespace App.Core.Interfaces.SuperAdmin
{
    public interface ISuperAdminLogService
    {
        Task<PagedResultDto<AuditLogDto>> GetAuditLogList(PageFilterDto request);
        Task<PagedResultDto<LoginLogDto>> GetLoginLogList(PageFilterDto request);
    }
}
