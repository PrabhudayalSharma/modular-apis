namespace App.Core.Models.Master
{
    public class RolesDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string CodeKey { get; set; }
        public bool? IsSystem { get; set; }
        public int TotalRecords { get; set; }
    }
}