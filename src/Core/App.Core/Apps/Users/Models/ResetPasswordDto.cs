namespace App.Core.Apps.Users.Models
{
    public sealed class ResetPasswordDto
    {
        public int Id { get; set; }
        public string ForgotToken { get; set; }
        public string NewPassword { get; set; }
        public string OrgnizationKey { get; set; }
    }
}
