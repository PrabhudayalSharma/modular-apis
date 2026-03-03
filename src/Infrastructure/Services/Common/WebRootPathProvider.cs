using App.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace Infrastructure.Services.Common
{
    public class WebRootPathProvider : IWebRootPathProvider
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public WebRootPathProvider(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public string GetWebRootPath()
        {
            return _webHostEnvironment.WebRootPath;
        }
    }
}
