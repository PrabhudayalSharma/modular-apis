namespace App.Core.Models.InternalMail
{
    public class DropdownResponse
    {
        public int UserId { get; set; }
        public string Value { get; set; }
        public int UserType { get; set; }
    }
    public class DropDownRequest
    {
        public string SearchText { get; set; } = "";
        public int OrganizationID { get; set; } = 0;
    }
}
