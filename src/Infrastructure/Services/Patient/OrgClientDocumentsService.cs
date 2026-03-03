using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.OrgClientDocuments;
using Dapper;
using Domain.Entities.Patient;
using Mapster;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Patient
{
    [TransientService]
    public class OrgClientDocumentsService : IOrgClientDocumentsService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<ClientDocuments> _repository;
        private readonly ILogger<OrgClientDocumentsService> _logger;
        private readonly ISaveGetFiles _saveGetFiles;

        public OrgClientDocumentsService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<ClientDocuments> repository, ILogger<OrgClientDocumentsService> logger, ISaveGetFiles saveGetFiles)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;
            _saveGetFiles = saveGetFiles;

        }
        public async Task<AppResponse<OrgClientsDocumentsDto>> AddUpdateDeleteOrgClientDocuments(OrgClientsDocumentsDto clientDto)
        {
            if (clientDto.ClientDocId == 0)
            {
                if (!String.IsNullOrEmpty(clientDto.DocumentBase64Image))
                {
                    clientDto.DocumentFrontImageUrl = _saveGetFiles.SavePatientDocuments(clientDto.DocumentBase64Image, clientDto.ClientId);
                }

                var checkUser = await _repository.FirstOrDefaultAsync(x => x.ClientId == clientDto.ClientId && x.ClientDocId == 0);
                if (checkUser != null)
                {
                    return AppResponse.Fail(clientDto, CommonMessageTemplates.Exists);
                }
                else
                {
                    var documentsDetails = new ClientDocuments()
                    {
                        ClientId = clientDto.ClientId,
                        ClientDocId = clientDto.ClientDocId,
                        DocumentTypeId = clientDto.DocumentTypeId,
                        DocumentExpirationDate = clientDto.DocumentExpirationDate,
                        DocumentTitle = clientDto.DocumentTitle,
                        OrgMemberUserId = clientDto.OrgMemberUserId,
                        DocumentFrontImageUrl = clientDto.DocumentFrontImageUrl,
                    };

                    await _repository.AddAsync(documentsDetails);
                    return AppResponse.Success(clientDto, $"Document {CommonMessageTemplates.AddedSuccessfully}", HttpStatusCodes.OK);
                }
            }
            else
            {
                var documentsUpdateDetails = await _repository.FirstOrDefaultAsync(x => x.ClientDocId == clientDto.ClientDocId);

                if (documentsUpdateDetails != null)
                {
                    if (clientDto.IsDeleted == true)
                    {
                        await _repository.DeleteAsync(documentsUpdateDetails);
                        return AppResponse.Success(clientDto, $"Document {CommonMessageTemplates.DeletedSuccessfully}", HttpStatusCodes.OK);
                    }

                    if (!String.IsNullOrEmpty(clientDto.DocumentBase64Image))
                    {
                        if (clientDto.DocumentFrontImageUrl != documentsUpdateDetails.DocumentFrontImageUrl)
                        {
                            clientDto.DocumentFrontImageUrl = _saveGetFiles.SavePatientDocuments(clientDto.DocumentBase64Image, clientDto.ClientId);
                        }
                        else
                        {
                            clientDto.DocumentFrontImageUrl = documentsUpdateDetails.DocumentFrontImageUrl;
                        }
                    }
                    documentsUpdateDetails.ClientId = clientDto.ClientId;
                    documentsUpdateDetails.OrgMemberUserId = clientDto.OrgMemberUserId;
                    documentsUpdateDetails.DocumentTypeId = clientDto.DocumentTypeId;
                    documentsUpdateDetails.DocumentExpirationDate = clientDto.DocumentExpirationDate;
                    documentsUpdateDetails.DocumentTitle = clientDto.DocumentTitle;
                    documentsUpdateDetails.DocumentFrontImageUrl = clientDto.DocumentFrontImageUrl;
                }
                await _repository.UpdateAsync(documentsUpdateDetails);
                return AppResponse.Success(clientDto, $"Document {CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);
            }
        }
        public async Task<PagedResultDto<OrgClientDocumentsResponseDto>> GetAllOrgClientDocumentsList(PageFilterDto request, int clientId, int documentypeId, int orgMemberId)
        {
            var dbParams = new
            {
                clientId = clientId,
                documentypeId = documentypeId,
                orgMemberId = orgMemberId,
                pageNumber = request.PageNumber,
                pageSize = request.PageSize,
                sortColumn = request.SortColumn,
                sortOrder = request.SortOrder,
                searchText = request.SearchText,
            };

            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
                await connection.QueryAsync<OrgClientDocumentsResponseDto>
                (
                    "usp_GetAllOrgClientDocumentsList",
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList();

            foreach (var item in result)
            {
                if (!String.IsNullOrEmpty(item.DocumentFrontImageUrl))
                {
                    item.DocumentExtension = System.IO.Path.GetExtension(item.DocumentFrontImageUrl);
                    item.DocumentBase64Image = _saveGetFiles.GetPatientDocuments(item.DocumentFrontImageUrl, item.ClientId);
                }
            }
            return new PagedResultDto<OrgClientDocumentsResponseDto>
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Records = result,
                TotalRecords = result.FirstOrDefault()?.totalrecords ?? 0
            };
        }

        public async Task<AppResponse<OrgClientDocumentsResponseDto>> GetOrgClientDocumentsById(int ClientDocId)
        {
            var clientDocuments = await _repository.FirstOrDefaultAsync(x => x.ClientDocId == ClientDocId && x.IsActive == true && x.IsDeleted == false);

            if (clientDocuments != null)
            {
                OrgClientDocumentsResponseDto clientDocumentDto = clientDocuments.Adapt<OrgClientDocumentsResponseDto>();
                if (!String.IsNullOrEmpty(clientDocumentDto.DocumentFrontImageUrl))
                {
                    clientDocumentDto.DocumentExtension = System.IO.Path.GetExtension(clientDocumentDto.DocumentFrontImageUrl);
                    clientDocumentDto.DocumentBase64Image = _saveGetFiles.GetPatientDocuments(clientDocumentDto.DocumentFrontImageUrl, clientDocumentDto.ClientId);
                }
                return AppResponse.Success(clientDocumentDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            return AppResponse.Fail<OrgClientDocumentsResponseDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
        }
    }
}
