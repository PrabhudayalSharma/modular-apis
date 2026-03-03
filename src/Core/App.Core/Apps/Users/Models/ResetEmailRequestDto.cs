namespace App.Core.Apps.Users.Models
{
    public sealed class ResetEmailRequestDto
    {
        public string email { get; set; }
        public string reset_link { get; set; }
        public string OrgnizationKey { get; set; }
    }
}
