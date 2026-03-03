using System.Collections.Generic;
namespace App.Core.Models.Agency
{
    public class ModuleScreenActionRequestDto
    {
        public int Roleid { get; set; }
        public bool IsChkPermission { get; set; } = false;
        public bool IsList { get; set; } = false;
    }

    public class PermissionsRequestDto
    {
        public List<ModuleScreenActionPermissions> Permissions { get; set; }
    }
    public class ModuleScreenActionPermissions
    {
        public int PermissionId { get; set; }
        public int Id { get; set; }
        public int RoleId { get; set; }
        public int? ModuleId { get; set; }
        public int? ScreenId { get; set; }
        public int? ActionId { get; set; }
        public bool Permission { get; set; }
        public bool isModuleAccess { get; set; }
        public bool isScreenAccess { get; set; }
    }
}
