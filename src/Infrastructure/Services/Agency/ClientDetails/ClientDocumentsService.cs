using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Agency.ClientDetails;
using App.Core.Models.Agency.ClientDetails;
using Dapper;
using Domain.Entities.Patient;
using Mapster;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency.ClientDetails
{
    [TransientService]
    public class ClientDocumentsService : IClientDocumentsService
    {
        private readonly IConfiguration _configuration;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<ClientDocuments> _repository;
        private readonly ILogger<ClientDocumentsService> _logger;
        private readonly ISitePreferenceService _sitePreferenceService;
        private readonly IFileOperationService _fileOperationService;


        public ClientDocumentsService(IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<ClientDocuments> repository, ILogger<ClientDocumentsService> logger,
             ISitePreferenceService sitePreferenceService, IFileOperationService fileOperationService
             )
        {
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;
            _sitePreferenceService = sitePreferenceService;
            _fileOperationService = fileOperationService;
        }

        public async Task<AppResponse<ClientDocuments>> AddUpdateClientDocuments(ClientsDocumentsDto clientsDocumentsDto)
        {
            ClientDocuments clientDocuments = null;
            if (clientsDocumentsDto.ClientDocId == 0)
            {
                if (!String.IsNullOrEmpty(clientsDocumentsDto.DocumentBase64Image))
                {
                    SaveDocuments(clientsDocumentsDto);
                }
                var documentsDetails = new ClientDocuments()
                {
                    ClientId = clientsDocumentsDto.ClientId,
                    ClientDocId = clientsDocumentsDto.ClientDocId,
                    DocumentTypeId = clientsDocumentsDto.DocumentTypeId,
                    DocumentExpirationDate = clientsDocumentsDto.DocumentExpirationDate,
                    DocumentTitle = clientsDocumentsDto.DocumentTitle,
                    OrgMemberUserId = clientsDocumentsDto.OrgMemberUserId,
                    DocumentFrontImageUrl = clientsDocumentsDto.DocumentFrontImageUrl,
                };
                await _repository.AddAsync(documentsDetails);
                return AppResponse.Success(documentsDetails, $"Document {CommonMessageTemplates.AddedSuccessfully}", HttpStatusCodes.OK);
            }
            else
            {
                //Documents Details
                clientDocuments = await _repository.FirstOrDefaultAsync(x => x.ClientDocId == clientsDocumentsDto.ClientDocId);

                if (clientDocuments != null)
                {
                    if (clientsDocumentsDto.IsDeleted == true)
                    {
                        await _repository.DeleteAsync(clientDocuments);
                        return AppResponse.Success(clientDocuments, CommonMessageTemplates.DeletedSuccessfully, HttpStatusCodes.OK);
                    }

                    if (!String.IsNullOrEmpty(clientsDocumentsDto.DocumentBase64Image))
                    {
                        if (clientsDocumentsDto.DocumentFrontImageUrl != clientDocuments.DocumentFrontImageUrl)
                        {
                            SaveDocuments(clientsDocumentsDto);
                        }
                        else
                        {
                            clientsDocumentsDto.DocumentFrontImageUrl = clientDocuments.DocumentFrontImageUrl;
                        }
                    }
                    clientDocuments.ClientId = clientsDocumentsDto.ClientId;
                    clientDocuments.OrgMemberUserId = clientsDocumentsDto.OrgMemberUserId;
                    clientDocuments.DocumentTypeId = clientsDocumentsDto.DocumentTypeId;
                    clientDocuments.DocumentExpirationDate = clientsDocumentsDto.DocumentExpirationDate;
                    clientDocuments.DocumentTitle = clientsDocumentsDto.DocumentTitle;
                    clientDocuments.DocumentFrontImageUrl = clientsDocumentsDto.DocumentFrontImageUrl;
                    await _repository.UpdateAsync(clientDocuments);
                    return AppResponse.Success(clientDocuments, $"Document {CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);
                }
                return AppResponse.Fail(clientDocuments, $"Document {CommonMessageTemplates.NotFound}", HttpStatusCodes.OK);
            }
        }

        public async Task<PagedResultDto<ClientsDocumentsDto>> GetClientDocList(int clientID, int documentTypeId, PageFilterDto filter)
        {
            var dbParams = new
            {
                pageNumber = filter.PageNumber,
                pageSize = filter.PageSize,
                sortColumn = filter.SortColumn,
                sortOrder = filter.SortOrder,
                searchText = filter.SearchText,
                clientId = clientID,
                documentypeId = documentTypeId,
            };

            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
                await connection.QueryAsync<ClientsDocumentsDto>
                (
                    "usp_GetClientDocumentInfo",
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList();
            foreach (var item in result)
            {
                if (!String.IsNullOrEmpty(item.DocumentFrontImageUrl))
                {
                    item.DocumentExtension = System.IO.Path.GetExtension(item.DocumentFrontImageUrl);
                    item.DocumentBase64Image = GetDocuments(item);
                }
            }
            return new PagedResultDto<ClientsDocumentsDto>
            {
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                Records = result,
                TotalRecords = result.FirstOrDefault()?.totalrecords ?? 0
            };
        }
        public async Task<AppResponse<ClientsDocumentsDto>> GetClientDocumentById(int clientDocId)
        {
            var clientDocuments = await _repository.FirstOrDefaultAsync(x => x.ClientDocId == clientDocId && x.IsActive == true && x.IsDeleted == false);

            if (clientDocuments != null)
            {
                ClientsDocumentsDto clientDocumentDto = clientDocuments.Adapt<ClientsDocumentsDto>();
                if (!String.IsNullOrEmpty(clientDocumentDto.DocumentFrontImageUrl))
                {
                    clientDocumentDto.DocumentBase64Image = GetDocuments(clientDocumentDto);
                }
                return AppResponse.Success(clientDocumentDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            return AppResponse.Fail<ClientsDocumentsDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);

        }

        private string GetDocuments(ClientsDocumentsDto clientsDocumentsDto)
        {
            var options = _sitePreferenceService
                .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(clientsDocumentsDto.DocumentFrontImageUrl))
                return null;

            var fileDetail = _fileOperationService.GetPatientFile(options, _currentUserService.OrganizationId, clientsDocumentsDto.ClientId, clientsDocumentsDto.DocumentFrontImageUrl);
            var fileDetailInstance = new FileDetailDto
            {
                FileData = fileDetail.FileData,
                ContentType = fileDetail.ContentType,
                FileName = fileDetail.FileName
            };

            clientsDocumentsDto.DocumentBase64Image = fileDetailInstance.ToBase64String();

            return clientsDocumentsDto.DocumentBase64Image;
        }

        private void SaveDocuments(ClientsDocumentsDto clientsDocumentsDto)
        {
            var options = _sitePreferenceService
                .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(clientsDocumentsDto.DocumentBase64Image))
                return;

            clientsDocumentsDto.DocumentFrontImageUrl = _fileOperationService.SavePatientFile(options, _currentUserService.OrganizationId, clientsDocumentsDto.ClientId, clientsDocumentsDto.DocumentBase64Image);
        }
    }
}
