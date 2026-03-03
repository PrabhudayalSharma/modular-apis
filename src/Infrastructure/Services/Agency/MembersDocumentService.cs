using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency;
using Domain.Entities.Master;
using Domain.Entities.Organization;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency
{
    [TransientService]
    public class MembersDocumentService : IMembersDocumentService
    {
        private readonly IAppOrganizationDbContext _organizationdbContext;
        private readonly ICryptoManager _cryptoManager;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDapperContext _dapperContext;
        private readonly ISaveGetFiles _saveGetFiles;
        public MembersDocumentService
       (
           ICurrentUserService currentUserService,
           IAppOrganizationDbContext organizationdbContext,
           ICryptoManager cryptoManager,
           IDapperContext dapperContext,
           ISaveGetFiles saveGetFiles
       )
        {
            _organizationdbContext = organizationdbContext;
            _cryptoManager = cryptoManager;
            _currentUserService = currentUserService;
            _dapperContext = dapperContext;
            _saveGetFiles = saveGetFiles;
        }
        public async Task<AppResponse<MembersDocumentsDto>> AddUpdateMemberDocuments(MembersDocumentsDto MembersDocumentsDto)
        {
            string imageUrl = "";

            var CheckUser = _organizationdbContext.Set<OrgMemberInfo>().AsNoTracking()
            .Where(x => x.OrgMemberId == MembersDocumentsDto.OrgMemberUserId).FirstOrDefault();
            if (CheckUser != null)
            {
                //Documents Details
                if (MembersDocumentsDto.DocumentFrontImageUrl != null)
                {
                    imageUrl = SaveFile(MembersDocumentsDto.DocumentFrontImageUrl, MembersDocumentsDto.OrgMemberUserId);
                }

                var documentsDetails = new OrgMembersDocuments()
                {
                    OrgMemberUserId = MembersDocumentsDto.OrgMemberUserId,
                    DocumentTypeId = MembersDocumentsDto.DocumentTypeId,
                    DocumentExpirationDate = MembersDocumentsDto.DocumentExpirationDate,
                    DocumentTitle = MembersDocumentsDto.DocumentTitle,
                    DocumentFrontImageUrl = imageUrl,
                };
                await _organizationdbContext.Set<OrgMembersDocuments>().AddAsync(documentsDetails);
                await _organizationdbContext.SaveChangesAsync();

            }
            return AppResponse.Success(MembersDocumentsDto, $"Member Document {CommonMessageTemplates.AddedSuccessfully}", HttpStatusCodes.OK);

        }
        public string SaveFile(string fileData, int OrgMemberId)
        {

            var strimageurl = _saveGetFiles.SaveUserDocuments(fileData, OrgMemberId);
            return strimageurl;
        }
        public async Task<PagedResultDto<MembersDocumentsResponse>> GetMemberDocumentsById(int orgMembeDocId)
        {


            var documentTypes = await _organizationdbContext.Set<MasterDocumentType>().AsNoTracking().ToListAsync();
            var response = _organizationdbContext.Set<OrgMembersDocuments>().AsNoTracking().Where(Usr => Usr.OrgMemberUserId
            == orgMembeDocId && Usr.IsDeleted == false).Select(Usr => new MembersDocumentsResponse
            {
                OrgMemberUserId = Usr.OrgMemberUserId,
                OrgMemberDocId = Usr.OrgMemberDocId,
                DocumentTypeId = (Usr.DocumentTypeId).ToString(),
                DocumentExpirationDate = (DateTime)Usr.DocumentExpirationDate,
                DocumentTitle = Usr.DocumentTitle,
                DocumentFrontImageUrl = Usr.DocumentFrontImageUrl,
                IsActive = Usr.IsActive,
            }).OrderByDescending(x => x.OrgMemberDocId).ToList();

            List<MembersDocumentsResponse> docs = new List<MembersDocumentsResponse>();

            foreach (var member in response)
            {
                MembersDocumentsResponse model = new MembersDocumentsResponse()
                {
                    OrgMemberUserId = member.OrgMemberUserId,
                    OrgMemberDocId = member.OrgMemberDocId,
                    DocumentTypeId = (documentTypes.FirstOrDefault(doc => doc.DocumentTypeID == Convert.ToInt32(member.DocumentTypeId)).DocumentName == null ? "" : documentTypes.FirstOrDefault(doc => doc.DocumentTypeID == Convert.ToInt32(member.DocumentTypeId)).DocumentName),
                    DocumentExpirationDate = (DateTime)member.DocumentExpirationDate,
                    DocumentTitle = member.DocumentTitle,
                    DocumentFrontImageUrl = _saveGetFiles.GetUserDocuments(member.DocumentFrontImageUrl, member.OrgMemberUserId),
                    IsActive = member.IsActive,
                };
                docs.Add(model);
            }
            return new PagedResultDto<MembersDocumentsResponse>
            {
                PageNumber = 1,
                PageSize = docs.Count,
                Records = docs,
                TotalRecords = docs.Count
            };

        }
    }
}

