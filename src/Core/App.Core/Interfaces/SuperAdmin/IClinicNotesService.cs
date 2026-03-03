using App.Common.Models;
using App.Core.Models.SuperAdmin.ClinicNotes;
using System.Threading.Tasks;

namespace App.Core.Interfaces.SuperAdmin
{
    public interface IClinicNotesService
    {
        Task<AppResponse<ClinicNotesDto>> AddUpdateDeleteClinicNotes(ClinicNotesDto clinicNotesDto);
        Task<PagedResultDto<ClinicNotesResponceDto>> GetAllClinicNotesByOrgId(int OrgId, PageFilterDto request);
        Task<AppResponse<ClinicNotesResponceDto>> GetClinicNotesById(int ClinicNotesId);
    }
}
