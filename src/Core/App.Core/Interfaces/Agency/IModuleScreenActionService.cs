using App.Common.Models;
using App.Core.Models.Agency;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface IModuleScreenActionService
    {
        Task<PagedResultDto<MasterScreenPermissionDto>> GetModuleScreenActionList(ModuleScreenActionRequestDto requestDto);

        Task<AppResponse<string>> AddUpdatePermission(PermissionsRequestDto request);
    }
}
