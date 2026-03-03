using App.Common.Attributes;
using App.Common.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using System.Threading.Tasks;

namespace Infrastructure.Services.Common
{
    [TransientService]
    public class PdfDocumentService : IPdfDocumentService
    {
        private readonly IConverter _converter;

        public PdfDocumentService(
            IConverter converter)
        {
            _converter = converter;
        }

        //  [STAThread]
        public async Task<byte[]> GeneratePdf(string headercontent, string bodycontent, string footercontent)
        {
            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 18, Bottom = 18 },
            };

            var objectSettings = new ObjectSettings
            {
                PagesCount = true,
                HtmlContent = bodycontent,
                WebSettings = { DefaultEncoding = "utf-8", LoadImages = true },
                HeaderSettings = { FontSize = 8, HtmUrl = headercontent, Line = false, Spacing = 0.5 },
                FooterSettings = { FontSize = 8, HtmUrl = footercontent, Right = "Page [page] of [toPage]", Line = false, Spacing = 0.5 },
            };

            var htmlToPdfDocument = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings },
            };

            await Task.Delay(0);
            return _converter.Convert(htmlToPdfDocument);
        }
    }
}
