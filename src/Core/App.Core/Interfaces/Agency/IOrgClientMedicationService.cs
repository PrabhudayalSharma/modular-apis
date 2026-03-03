using App.Common.Models;
using App.Core.Models.Agency.Medication;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface IOrgClientMedicationService
    {
        Task<AppResponse<MedicationDto>> AddUpdateDeleteClientMedication(MedicationDto medicationDto);
        Task<PagedResultDto<MedicationDto>> GetAllClientMedication(PageFilterDto filter, int ClientId);
        Task<AppResponse<MedicationDto>> GetClientMedicationById(int ClientMedicationId);
    }
}
