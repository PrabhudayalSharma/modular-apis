using App.Common.Models;
using App.Core.Models.SuperAdmin;
using System.Threading.Tasks;

namespace App.Core.Interfaces.SuperAdmin
{
    public interface IDatabaseService
    {
        Task<AppResponse<DatabaseDto>> AddUpdateDatabase(DatabaseDto databaseDto);
        Task<PagedResultDto<DatabseResponseDto>> GetAllDataBaseDetails(PageFilterDto request);
        Task<AppResponse<DatabseResponseDto>> GetDatabaseById(int databaseDetailId);
        Task<AppResponse<string>> SetActiveInactiveDatabase(DatabaseActiveDto request);
        //Task<AppResponse<DatabaseDto>> AddUpdateDatabase(DatabaseDto databaseDto);
        //Task<AppResponse<DatabaseDto>> GetDatabaseById(int databaseDetailId);
        //Task<PagedResultDto<DatabaseDto>> GetAllDatabaseDetails(PageFilterDto filter);
        //Task<AppResponse<string>> DeleteDatabase(int databaseDetailId);
    }
}
