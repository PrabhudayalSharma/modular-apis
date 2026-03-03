using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterRecurringScheduleService
    {
        Task<AppResponse<MasterRecurringScheduleDto>> AddMasterRecurringSchedule(MasterRecurringScheduleDto model);
        Task<AppResponse<MasterRecurringScheduleDto>> UpdateMasterRecurringSchedule(MasterRecurringScheduleDto model);
        Task<PagedResultDto<MasterRecurringScheduleDto>> GetMasterRecurringScheduleList(PageFilterDto model);
        Task<AppResponse<MasterRecurringScheduleDto>> GetMasterRecurringScheduleById(int id);
        Task<AppResponse> DeleteMasterRecurringSchedule(int id);
    }
}