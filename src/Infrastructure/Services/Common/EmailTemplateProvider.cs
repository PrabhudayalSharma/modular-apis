using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using System.IO;

namespace Infrastructure.Services.Common
{
    [ScopedService]
    public class EmailTemplateProvider : IEmailTemplateProvider
    {
        private readonly IWebRootPathProvider _webRootPathProvider;
        private readonly string _EmailTemplatesDirectory = "EmailTemplates";

        public EmailTemplateProvider(IWebRootPathProvider webRootPathProvider)
        {
            _webRootPathProvider = webRootPathProvider;
        }

        public string GetTemplateContents(EmailTemplateOptions options)
        {
            var filePath = Path.Combine(_webRootPathProvider.GetWebRootPath(), _EmailTemplatesDirectory, $"{options}.html");

            if (File.Exists(filePath))
                return File.ReadAllText(filePath);

            return string.Empty;
        }
    }
}
