using System.IO;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface IGeneratePDFService
    {
        Task<MemoryStream> GeneratePdffromTemplate();
        Task<MemoryStream> GeneratePdffromHtml(string htmlContent);
    }
}
