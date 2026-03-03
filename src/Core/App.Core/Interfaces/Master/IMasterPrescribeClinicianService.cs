using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterPrescribeClinicianService
    {
        Task<AppResponse<MasterPrescribeClinicianDto>> AddMasterPrescribeClinician(MasterPrescribeClinicianDto model);
        Task<AppResponse<MasterPrescribeClinicianDto>> UpdateMasterPrescribeClinician(MasterPrescribeClinicianDto model);
        Task<PagedResultDto<MasterPrescribeClinicianDto>> GetMasterPrescribeClinicianList(PageFilterDto model);
        Task<AppResponse<MasterPrescribeClinicianDto>> GetMasterPrescribeClinicianById(int id);
        Task<AppResponse> DeleteMasterPrescribeClinician(int id);
    }
}