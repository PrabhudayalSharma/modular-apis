using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterAppointmentTypeService
    {
        Task<AppResponse<MasterAppointmentTypeDto>> AddMasterAppointmentType(MasterAppointmentTypeDto model);
        Task<AppResponse<MasterAppointmentTypeDto>> UpdateMasterAppointmentType(MasterAppointmentTypeDto model);
        Task<PagedResultDto<MasterAppointmentTypeDto>> GetMasterAppointmentTypeList(PageFilterDto model);
        Task<AppResponse<MasterAppointmentTypeDto>> GetMasterAppointmentTypeById(int id);
        Task<AppResponse> DeleteMasterAppointmentType(int id);
    }
}