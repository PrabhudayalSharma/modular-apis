using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Common
{
    [ScopedService]
    public class PdfTemplateProvider : IPdfTemplateProvider
    {
        private readonly IWebRootPathProvider _webRootPathProvider;
        private readonly string _PdfTemplatesDirectory = "PdfTemplates";

        public PdfTemplateProvider(IWebRootPathProvider webRootPathProvider)
        {
            _webRootPathProvider = webRootPathProvider;
        }

        public string GetTemplateContents(PdfTemplateOption options)
        {
            var filePath = Path.Combine(_webRootPathProvider.GetWebRootPath(), _PdfTemplatesDirectory, $"{options}.html");

            if (File.Exists(filePath))
                return File.ReadAllText(filePath);

            return string.Empty;
        }

        public string GetTempFileUrl(string htmlContent)
        {


            byte[] byteArray = Encoding.ASCII.GetBytes(htmlContent);
            MemoryStream stream = new MemoryStream(byteArray);

            var fileName = System.Guid.NewGuid().ToString() + ".html";

            string path = Path.Combine(_webRootPathProvider.GetWebRootPath(), "temp_files");
            DirectoryInfo info = new DirectoryInfo(path);
            if (!info.Exists)
            {
                info.Create();
            }
            path = Path.Combine(path, fileName);

            using (FileStream outputFileStream = new FileStream(path, FileMode.Create))
            {
                stream.CopyTo(outputFileStream);
            }

            return path;


        }

        public async Task DeleteTempFile(string headerfile, string footerfile)
        {
            try
            {
                await Task.Run(async () =>
                {

                    if (!string.IsNullOrEmpty(headerfile))
                    {
                        if (File.Exists(headerfile))
                        {
                            // If file found, delete it
                            File.Delete(headerfile);
                        }
                    }
                    if (!string.IsNullOrEmpty(footerfile))
                    {
                        if (File.Exists(footerfile))
                        {
                            // If file found, delete it
                            File.Delete(footerfile);
                        }
                    }

                });
            }
            catch (Exception ex)
            {

            }


        }
    }
}
