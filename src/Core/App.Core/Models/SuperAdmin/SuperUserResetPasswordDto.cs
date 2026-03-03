namespace App.Core.Models.SuperAdmin
{
    public sealed class SuperUserResetPasswordDto
    {
        public int Id { get; set; }
        public string ForgotToken { get; set; }
        public string NewPassword { get; set; }
    }
}
