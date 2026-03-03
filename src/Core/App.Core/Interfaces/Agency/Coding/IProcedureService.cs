using App.Common.Models;
using App.Core.Models.Agency.Coding;
using App.Core.Models.Agency.Procedures;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency.Coding
{
    public interface IProcedureService
    {
        Task<AppResponse<ProcedureRequestDto>> AddUpdateProcedure(ProcedureRequestDto ProcedureDtos);
        Task<PagedResultDto<ProcedureResponseDto>> GetProcedureList(int OrgId, PageFilterDto request);
        Task<AppResponse<ProcedureResponseDto>> GetProcedureById(int ProcedureAppointmentId);
    }
}
