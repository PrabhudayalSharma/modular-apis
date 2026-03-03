using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMentalTypeService
    {
        Task<AppResponse<MentalTypeDto>> AddMentalType(MentalTypeDto model);
        Task<AppResponse<MentalTypeDto>> UpdateMentalType(MentalTypeDto model);
        Task<PagedResultDto<MentalTypeDto>> GetMentalTypeList(PageFilterDto model);
        Task<AppResponse<MentalTypeDto>> GetMentalTypeById(int id);
        Task<AppResponse> DeleteMentalType(int id);
    }
}