using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterWeekDaysService
    {
        Task<AppResponse<MasterWeekDaysDto>> AddMasterWeekDays(MasterWeekDaysDto model);
        Task<AppResponse<MasterWeekDaysDto>> UpdateMasterWeekDays(MasterWeekDaysDto model);
        Task<PagedResultDto<MasterWeekDaysDto>> GetMasterWeekDaysList(PageFilterDto model);
        Task<AppResponse<MasterWeekDaysDto>> GetMasterWeekDaysById(int id);
        Task<AppResponse> DeleteMasterWeekDays(int id);
    }
}