namespace App.Core.Models.Agency
{
    public class MasterScreenPermissionDto
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleIcon { get; set; }
        public string ModuleNavigationLink { get; set; }
        public int MenudisplayOrder { get; set; }
        public int ScreenId { get; set; }
        public string ScreenIcon { get; set; }
        public string ScreenNavigationLink { get; set; }
        public string ScreenName { get; set; }
        public int ScreendisplayOrder { get; set; }
        public bool ScreenActive { get; set; }
        public int ActionId { get; set; }
        public string ActionName { get; set; }
        public int ActiondisplayOrder { get; set; }
        public bool ActionActive { get; set; }
        public bool isModuleAccess { get; set; }
        public bool isScreenAccess { get; set; }
        public bool isActionAccess { get; set; }
        public int PermissionId { get; set; }

        public bool isMenu { get; set; }
    }
}
