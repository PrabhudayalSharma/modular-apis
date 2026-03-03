using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Agency.EducationContent;
using App.Core.Models.Agency.EducationContent;
using Dapper;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency.EducationContent
{
    [TransientService]
    public class EducationContentService : IEducationContentService
    {

        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly ISaveGetFiles _saveGetFiles;
        public EducationContentService(
          IDapperContext dapperContext,
          ICurrentUserService currentUserService, ISaveGetFiles saveGetFiles
          )
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
            _saveGetFiles = saveGetFiles;
        }

        public async Task<AppResponse<EducationContentRequestDto>> AddUpdateEducationContent(EducationContentRequestDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();


            if (request.fileData != "")
            {
                request.AttachedFileUrl = SaveFile(request.fileData, 0);
            }

            var dbParams = new
            {

                EContentId = request.EContentId,
                Title = request.Title,
                CategoryIds = request.CategoryIds,
                Content = request.Content,
                AttachedFileUrl = request.AttachedFileUrl,
                IsCommon = request.IsCommon,
                AssignedToRoles = request.RoleIds,
                UserId = _currentUserService.UserId,
                OrganizationId = _currentUserService.OrganizationId,
                IpAddress = _currentUserService.IpAddress,
                IsActive = request.IsActive,
                Action = request.Action
            };

            var response = await connection.QueryFirstOrDefaultAsync<dynamic>
            (
                DapperConstants.usp_ecmSaveEducationContentDetails,
                dbParams,
                commandType: CommandType.StoredProcedure
            );
            Boolean responsems = response.IsSuccess;

            if (responsems)
                return AppResponse.Success(request, response.Message, HttpStatusCodes.OK);
            else
                return AppResponse.Fail(request, response.Message, HttpStatusCodes.Forbidden);

        }
        public string SaveFile(string fileData, int userid)
        {
            var strimageurl = "";
            if (userid == 0)
            {
                strimageurl = _saveGetFiles.SaveRawImage(fileData);
            }
            else
            {
                strimageurl = _saveGetFiles.SaveUserDocuments(fileData, userid);
            }
            return strimageurl;
        }
        public async Task<PagedResultDto<EducationContentResponseDto>> GetEducationContentList(EducationContentListRequestDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                pageNumber = request.PageNumber,
                pageSize = request.PageSize,
                sortColumn = request.SortColumn,
                sortOrder = request.SortOrder,
                searchText = request.SearchText,
                OrganizationId = _currentUserService.OrganizationId
            };
            var records = await connection.QueryAsync<EducationContentResponseDto>(
               DapperConstants.usp_ecm_GetEducationContentList,
               dbParams,
               commandType: CommandType.StoredProcedure
           );
            var dataList = records.ToList();
            var response = new PagedResultDto<EducationContentResponseDto>
            {
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.TotalRecord ?? 0,
            };
            return response;
        }

        public async Task<PagedResultDto<EducationContentResponseDto>> GetEducationContentListByLogInId(EducationContentListRequestDto request)
        {

            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                pageNumber = request.PageNumber,
                pageSize = request.PageSize,
                sortColumn = request.SortColumn,
                sortOrder = request.SortOrder,
                searchText = request.SearchText,
                OrganizationId = _currentUserService.OrganizationId,
                UserId = _currentUserService.UserId,

            };
            var records = await connection.QueryAsync<EducationContentResponseDto>(
               DapperConstants.usp_ecm_GetEducationContentListById,
               dbParams,
               commandType: CommandType.StoredProcedure
           );
            var dataList = records.ToList();
            var response = new PagedResultDto<EducationContentResponseDto>
            {
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.TotalRecord ?? 0,
            };
            return response;
        }

        public async Task<AppResponse<EducationContentResponseDto>> GetEducationContentDetailsById(int contentId)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                pageNumber = 1,
                pageSize = 1,
                sortColumn = "",
                sortOrder = "",
                searchText = "",
                OrganizationId = _currentUserService.OrganizationId,
                UserId = _currentUserService.UserId,
                EContentId = contentId

            };
            var records = await connection.QueryFirstOrDefaultAsync<EducationContentResponseDto>(
               DapperConstants.usp_ecm_GetEducationContentListById,
               dbParams,
               commandType: CommandType.StoredProcedure
           );

            return AppResponse.Success(records, "", HttpStatusCodes.OK);

        }
    }
}
