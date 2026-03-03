using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMentalStatusExaminationService
    {
        Task<AppResponse<MentalStatusExaminationDto>> AddMentalStatusExamination(MentalStatusExaminationDto model);
        Task<AppResponse<MentalStatusExaminationDto>> UpdateMentalStatusExamination(MentalStatusExaminationDto model);
        Task<PagedResultDto<MentalStatusExaminationDto>> GetMentalStatusExaminationList(PageFilterDto model);
        Task<AppResponse<MentalStatusExaminationDto>> GetMentalStatusExaminationById(int id);
        Task<AppResponse> DeleteMentalStatusExamination(int id);
    }
}