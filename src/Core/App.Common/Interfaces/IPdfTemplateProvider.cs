using App.Common.Constants;
using System.Threading.Tasks;

namespace App.Common.Interfaces
{
    public interface IPdfTemplateProvider
    {
        string GetTemplateContents(PdfTemplateOption options);
        string GetTempFileUrl(string htmlContent);
        Task DeleteTempFile(string headerfile, string footerfile);
    }
}
