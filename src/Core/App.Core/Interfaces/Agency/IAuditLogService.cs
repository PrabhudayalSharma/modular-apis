using App.Common.Models;
using App.Core.Models.Agency.AuditLog;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface IAuditLogService
    {
        Task<PagedResultDto<AuditLogDto>> GetAuditLogList(PageFilterDto request);
        Task<PagedResultDto<LoginLogDto>> GetLoginLogList(PageFilterDto request);
    }
}
