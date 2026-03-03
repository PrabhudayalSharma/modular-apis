using System.Threading.Tasks;

namespace App.Common.Interfaces
{
    public interface IPdfDocumentService
    {
        Task<byte[]> GeneratePdf(string headercontent, string bodycontent, string footercontent);
    }
}
