using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Core.Interfaces.Agency;
using App.Core.Interfaces.Master;
using App.Core.Models.SuperAdmin.Organizations;
using Dapper;
using Infrastructure.Extensions;
using System;
using System.Data;
using System.Dynamic;
using System.IO;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency
{
    [TransientService]
    public class GeneratePDFService : IGeneratePDFService
    {
        private readonly IPdfTemplateProvider _pdfTemplateProvider;
        private readonly IPdfDocumentService _pdfDocumentService;
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly ISaveGetFiles _saveGetFiles;
        private readonly ISitePreferenceService _sitePreferenceService;
        private readonly string _application_logo;
        private readonly IMastersService _mastersService;

        public GeneratePDFService
        (
            IDapperContext dapperContext,
            ICurrentUserService currentUserService,
            ISaveGetFiles saveGetFiles,
            IPdfTemplateProvider pdfTemplateProvider,
            IPdfDocumentService pdfDocumentService,
            ISitePreferenceService sitePreferenceService,
            IMastersService mastersService
        )
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
            _saveGetFiles = saveGetFiles;
            _pdfTemplateProvider = pdfTemplateProvider;
            _pdfDocumentService = pdfDocumentService;
            _application_logo = sitePreferenceService
                .GetPreferenceValue(SitePreferenceOptions.application_logo);

            _mastersService = mastersService;
        }

        public async Task<MemoryStream> GeneratePdffromTemplate()
        {
            MemoryStream memoryStream = new MemoryStream();

            dynamic expando = new ExpandoObject();
            expando.FirstName = "Test";
            expando.LastName = "unknown";
            expando.providerName = "Test Provider";
            expando.OrganizationName = "Test Organization";
            expando.FacilitiePhone = "+919898989898";
            expando.Address = "Nagpur";
            expando.Contact = "Tel:+919898989898 Email:test@test.com";

            var headerContnents = _pdfTemplateProvider
                .GetTemplateContents(PdfTemplateOption.PdfHeader);

            if (!string.IsNullOrWhiteSpace(headerContnents))
            {
                headerContnents = headerContnents.Replace("{{application_logo}}", $"{_application_logo}");
                headerContnents = headerContnents.Replace("{{organization_name}}", $"{expando.OrganizationName}");
                headerContnents = headerContnents.Replace("{{{address}}}", $"{expando.Address}");
                headerContnents = headerContnents.Replace("{{contact}}", $"{expando.Contact}");
            }

            var headerurl = _pdfTemplateProvider.GetTempFileUrl(headerContnents);

            var footerContnents = _pdfTemplateProvider
                .GetTemplateContents(PdfTemplateOption.PdfFooter);

            if (!string.IsNullOrWhiteSpace(footerContnents))
                footerContnents = footerContnents.Replace("{{footer_text}}", $"{expando.OrganizationName}");

            var footerurl = _pdfTemplateProvider.GetTempFileUrl(footerContnents);

            var templateContents = _pdfTemplateProvider
                .GetTemplateContents(PdfTemplateOption.TestTemplate);

            var listState = await _mastersService.GetAllState();

            var tablehtmldata = listState.Records.GetHtmlWithVerticalTable();
            var tablehtmlheaderdata = listState.Records.GetHtmlTablewithVerticaleHeader("State");

            if (!string.IsNullOrWhiteSpace(templateContents))
            {
                templateContents = templateContents.Replace("{{user_name}}", $"{expando.FirstName} {expando.LastName}");
                templateContents = templateContents.Replace("{{provider_name}}", $"{expando.providerName}");
                templateContents = templateContents.Replace("{{organization_name}}", $"{expando.OrganizationName}");
                templateContents = templateContents.Replace("{{povider_phone}}", $"{expando.FacilitiePhone}");
                templateContents = templateContents.Replace("{{appointment_date}}", $"{DateTime.Now.ToString("MM/dd/yyyy")}");
                templateContents = templateContents.Replace("{{appointment_time}}", $"{DateTime.Now.ToString("hh:mm tt")}");
                templateContents = templateContents.Replace("{{table_data}}", $"{tablehtmldata}");
                templateContents = templateContents.Replace("{{table_veticalheader_data}}", $"{tablehtmlheaderdata}");
            }

            try
            {
                var file = await _pdfDocumentService.GeneratePdf(headerurl, templateContents, footerurl);

                //replace table tag end
                memoryStream = new MemoryStream(file);
            }
            finally
            {
                await _pdfTemplateProvider.DeleteTempFile(headerurl, footerurl);
            }

            memoryStream.Seek(0, SeekOrigin.Begin);
            return memoryStream;
        }

        public async Task<MemoryStream> GeneratePdffromHtml(string htmlContent)
        {
            MemoryStream memoryStream = new MemoryStream();

            using var connection = _dapperContext.CreateMasterConnection();

            var dbParams = new
            {
                OrganizationId = 1,//_currentUserService.OrganizationId,
            };

            var response = await connection.QueryFirstOrDefaultAsync<OrganizationResponseIDDto>
            (
                "usp_GetOrganizationDetailsById",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var Contact = $"Tel: {response.MobileNo} Email: {response.Email}";
            var Address = $"{response.Address},  {response.City} ,{response.State},{response.ZipCode}";
            var headerContnents = _pdfTemplateProvider
                .GetTemplateContents(PdfTemplateOption.PdfHeader);

            if (!string.IsNullOrWhiteSpace(headerContnents))
            {
                headerContnents = headerContnents.Replace("{{application_logo}}", $"{_application_logo}");
                headerContnents = headerContnents.Replace("{{organization_name}}", $"{response.OrganizationName}");
                headerContnents = headerContnents.Replace("{{{address}}}", $"{Address}");
                headerContnents = headerContnents.Replace("{{contact}}", $"{Contact}");
            }

            var headerurl = _pdfTemplateProvider.GetTempFileUrl(headerContnents);

            var footerContnents = _pdfTemplateProvider
                .GetTemplateContents(PdfTemplateOption.PdfFooter);

            if (!string.IsNullOrWhiteSpace(footerContnents))
                footerContnents = footerContnents.Replace("{{footer_text}}", $"{"Copyright " + DateTime.Now.ToString("yyyy")}");

            var footerurl = _pdfTemplateProvider.GetTempFileUrl(footerContnents);

            try
            {
                var file = await _pdfDocumentService.GeneratePdf(headerurl, htmlContent, footerurl);

                //replace table tag end
                memoryStream = new MemoryStream(file);
            }
            finally
            {
                await _pdfTemplateProvider.DeleteTempFile(headerurl, footerurl);
            }

            memoryStream.Seek(0, SeekOrigin.Begin);
            return memoryStream;
        }
    }
}
