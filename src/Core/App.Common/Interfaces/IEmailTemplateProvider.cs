using App.Common.Constants;

namespace App.Common.Interfaces
{
    public interface IEmailTemplateProvider
    {
        public string GetTemplateContents(EmailTemplateOptions options);
    }
}
