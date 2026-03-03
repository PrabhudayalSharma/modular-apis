namespace App.Core.Models.SuperAdmin
{
    public sealed class SuperUserResetEmailRequestDto
    {
        public string email { get; set; }
        public string reset_link { get; set; }
    }
}
