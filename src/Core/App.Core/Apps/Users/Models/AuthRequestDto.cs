namespace App.Core.Apps.Users.Models
{
    public sealed class AuthRequestDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string PortalType { get; set; }
        public string OrgnizationKey { get; set; }
    }
}
