using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.ScreeningTools;
using Dapper;
using Domain.Entities.Master;
using Domain.Entities.Organization;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency
{
    [TransientService]
    public class ScreeningToolService : IScreeningToolService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly IOrganizationRepository<ScreeningToolInfo> _repository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<ScreeningToolService> _logger;

        public ScreeningToolService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<ScreeningToolInfo> repository, ILogger<ScreeningToolService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;

        }
        public async Task<AppResponse<string>> AssignScreeningTool(ScreeningToolDto request)
        {
            var data = _dbContext.Set<ScreeningToolInfo>().Where(x => x.IsComplete == true && x.ClientId == request.ClientId && x.IsDeleted == false && x.TypeId == request.TypeId).OrderByDescending(x => x.CreatedOn).FirstOrDefault();
            var dataTool = _dbContext.Set<ScreeningToolInfo>().Where(x => x.IsComplete == false && x.ClientId == request.ClientId && x.IsDeleted == false && x.TypeId == request.TypeId).FirstOrDefault();
            if (dataTool == null)
            {
                ScreeningToolInfo entity = new ScreeningToolInfo()
                {
                    ClientId = request.ClientId,
                    OrganizationId = _currentUserService.OrganizationId,
                    CreatedBy = _currentUserService.UserId,
                    CreatedOn = DateTime.Now,
                    TypeId = request.TypeId,
                    AssignedToId = request.AssignedToId,
                    IsComplete = false,
                    Version = data != null ? data.Version + 1 : 1,
                };

                _dbContext.Set<ScreeningToolInfo>().AddAsync(entity);
                await _dbContext.SaveChangesAsync();
                return AppResponse.Success("Success", "Screening Tool Assigned successfully", HttpStatusCodes.OK);
            }
            else
            {
                if (dataTool.AssignedToId == 1)
                {
                    return AppResponse.Fail("Warning", "Screening Tool is already Assigned to Self", HttpStatusCodes.OK);
                }
                else
                {
                    return AppResponse.Fail("Warning", "Screening Tool is already Assigned to Client", HttpStatusCodes.OK); ;
                }

            }
        }
        public async Task<AppResponse<List<GetQuestionsResponse>>> GetQuestionByTypeId(int TypeId)
        {
            List<GetQuestionsResponse> response = new List<GetQuestionsResponse>();
            response = _dbContext.Set<MasterScreeningToolQuestions>()
                .Where(x => x.TypeId == TypeId && x.IsDeleted == false && x.IsActive == true).Select(doc => new GetQuestionsResponse
                {
                    ScreeningToolQuestionId = doc.ScreeningToolQuestionId,
                    TypeId = doc.TypeId,
                    Question = doc.Question,
                }).ToList();

            if (response.Count() > 0)
            {
                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail(response, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }
        }
        public async Task<AppResponse<List<GetAssignedScreeningToolResponse>>> GetAssignedScreeningtoolByTypeId(int ClientId)
        {
            List<GetAssignedScreeningToolResponse> response = new List<GetAssignedScreeningToolResponse>();
            response = _dbContext.Set<ScreeningToolInfo>()
                .Where(x => x.IsDeleted == false && x.IsActive == true && x.ClientId == ClientId).Select(doc => new GetAssignedScreeningToolResponse
                {
                    ScreeningToolId = doc.ScreeningToolId,
                    TypeId = doc.TypeId,
                    TypeName = _dbContext.Set<MasterScreeningType>().Where(a => a.id == doc.TypeId).Select(a => a.type_name).FirstOrDefault(),
                    AssignedToId = doc.AssignedToId,
                    ClientId = doc.ClientId,
                    IsComplete = doc.IsComplete,
                }).ToList();

            if (response.Count() > 0)
            {
                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail(response, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }
        }
        public async Task<AppResponse<List<GetScreeningToolAnswersResponse>>> GetScreeningtoolById(int ScreeningToolId)
        {
            List<GetScreeningToolAnswersResponse> response = new List<GetScreeningToolAnswersResponse>();
            response = _dbContext.Set<ScreeningToolAnswers>()
                .Where(x => x.ScreeningToolId == ScreeningToolId).Select(doc => new GetScreeningToolAnswersResponse
                {
                    ScreeningToolAnswerId = doc.ScreeningToolAnswerId,
                    Version = doc.Version,
                    ScreeningToolId = doc.ScreeningToolId,
                    TypeId = doc.TypeId,
                    ClientId = doc.ClientId,
                    OrganizationId = doc.OrganizationId,
                    QuestionId = doc.QuestionId,
                    Question = _dbContext.Set<MasterScreeningToolQuestions>().Where(x => x.ScreeningToolQuestionId == doc.QuestionId).Select(x => x.Question).FirstOrDefault(),
                    Answer = doc.Answer,
                }).ToList();

            if (response.Count() > 0)
            {
                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail(response, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }
        }

        public async Task<AppResponse<string>> AddUpdateScreeningAnswer(ScreeningAnswerDto screeningAnswerDto)
        {
            int score = 0;
            var tooldata = _dbContext.Set<ScreeningToolInfo>().Where(x => x.ScreeningToolId == screeningAnswerDto.ScreeningToolId && x.IsDeleted == false).FirstOrDefault();

            foreach (var item in screeningAnswerDto.ScreeningAnswerListDto)
            {

                ScreeningToolAnswers entity = new ScreeningToolAnswers()
                {
                    ClientId = screeningAnswerDto.ClientId,
                    IsDeleted = false,
                    QuestionId = item.QuestionId,
                    Answer = item.Answer,
                    IsActive = true,
                    OrganizationId = _currentUserService.OrganizationId,
                    CreatedBy = _currentUserService.UserId,
                    CreatedOn = DateTime.Now,
                    Version = (int)tooldata.Version,
                    TypeId = screeningAnswerDto.TypeId,
                    ScreeningToolId = screeningAnswerDto.ScreeningToolId,
                };

                await _dbContext.Set<ScreeningToolAnswers>().AddAsync(entity);
                await _dbContext.SaveChangesAsync();

            }

            if (tooldata != null)
            {
                tooldata.Score = screeningAnswerDto.Score;
                tooldata.Result = screeningAnswerDto.Result;
                tooldata.IsComplete = true;
                tooldata.LastModifiedBy = _currentUserService.UserId;
                tooldata.LastModifiedOn = DateTime.Now;

                _dbContext.Set<ScreeningToolInfo>().Update(tooldata);
                await _dbContext.SaveChangesAsync();

            }

            return AppResponse.Success("ScreeningTool Answers added successfully", $"ScreeningTool Answers {CommonMessageTemplates.AddedSuccessfully}", HttpStatusCodes.OK);

        }

        public async Task<PagedResultDto<GetCompletedScreeningToolResponse>> GetCompletedScreeningtoolByTypeId(ScreeningToolFlterDto ScreeningToolFlterDto)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                clientId = ScreeningToolFlterDto.ClientId,
                typeId = ScreeningToolFlterDto.TypeId,
                startDate = ScreeningToolFlterDto.StartDate,
                endDate = ScreeningToolFlterDto.EndDate,
                pageNumber = ScreeningToolFlterDto.PageNumber,
                pageSize = ScreeningToolFlterDto.PageSize,
            };

            var records = await connection.QueryAsync<GetCompletedScreeningToolResponse>(
                "GetScreeningToolInfoWithDateFilter",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataList = records.ToList();
            var dataBaseResponse = new PagedResultDto<GetCompletedScreeningToolResponse>
            {
                Records = dataList,
                PageNumber = ScreeningToolFlterDto.PageNumber,
                PageSize = ScreeningToolFlterDto.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.totalrecords ?? 0,
            };
            return dataBaseResponse;
        }
    }
}

