using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Extensions;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.Diagnosis;
using Domain.Entities.Patient;
using Domain.Entities.Progress;
using Mapster;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency
{
    [TransientService]
    public class OrgClientDiagnosisService : IOrgClientDiagnosisService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly IOrganizationRepository<ProgressNoteDiagnosis> _repository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<OrgClientDiagnosisService> _logger;

        public OrgClientDiagnosisService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<ProgressNoteDiagnosis> repository, ILogger<OrgClientDiagnosisService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;

        }
        public async Task<AppResponse<DiagnosisDto>> AddUpdateDeleteClientDiagnosis(DiagnosisDto diagnosisDto)
        {
            ProgressNoteDiagnosis orgClientDiagnosis = null;
            if (diagnosisDto.ProgressNoteDiagnosisId == 0)
            {
                var CheckClient = await _dbContext.Set<ClientInfo>().FindAsync(diagnosisDto.ClientId);
                if (CheckClient == null)
                {
                    return AppResponse.Success(diagnosisDto, CommonMessageTemplates.DoesNotExists, HttpStatusCodes.NotFound);
                }
                orgClientDiagnosis = new ProgressNoteDiagnosis()
                {
                    AssessmentId = diagnosisDto.AssessmentId,
                    ClientId = diagnosisDto.ClientId,
                    DiagnosisDate = diagnosisDto.DiagnosisDate,
                    DiagnosisCode = diagnosisDto.DiagnosisCode,
                    Diagnosis = diagnosisDto.Diagnosis,
                    BillingOrder = diagnosisDto.BillingOrder,
                    CreatedOn = DateTime.Now,
                    CreatedBy = 0,
                    CreatedIpAddress = _currentUserService.IpAddress,
                    IsActive = diagnosisDto.IsActive,
                    IsDeleted = diagnosisDto.IsDeleted
                };
                await _repository.AddAsync(orgClientDiagnosis);
                return AppResponse.Success(diagnosisDto, CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
            }
            else
            {
                orgClientDiagnosis = await _repository.FirstOrDefaultAsync(x => x.ProgressNoteDiagnosisId == diagnosisDto.ProgressNoteDiagnosisId);
                if (diagnosisDto.IsDeleted == true)
                {
                    await _repository.DeleteAsync(orgClientDiagnosis);
                    return AppResponse.Success(diagnosisDto, CommonMessageTemplates.DeletedSuccessfully, HttpStatusCodes.OK);
                }
                orgClientDiagnosis.AssessmentId = diagnosisDto.AssessmentId;
                orgClientDiagnosis.ClientId = diagnosisDto.ClientId;
                orgClientDiagnosis.DiagnosisDate = diagnosisDto.DiagnosisDate;
                orgClientDiagnosis.DiagnosisCode = diagnosisDto.DiagnosisCode;
                orgClientDiagnosis.Diagnosis = diagnosisDto.Diagnosis;
                orgClientDiagnosis.BillingOrder = diagnosisDto.BillingOrder;
                orgClientDiagnosis.IsActive = diagnosisDto.IsActive;
                orgClientDiagnosis.IsDeleted = diagnosisDto.IsDeleted;

                await _repository.UpdateAsync(orgClientDiagnosis);
                return AppResponse.Success(diagnosisDto, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
            }
        }

        public async Task<AppResponse<StatusDiseasePlanRequest>> SetStatusDiseasePlan(StatusDiseasePlanRequest statusDiseasePlanRequest)
        {
            var res = await _repository.FirstOrDefaultAsync(x => x.ProgressNoteDiagnosisId == statusDiseasePlanRequest.ProgressNoteDiagnosisId && x.IsDeleted == false);
            if (res != null)
            {
                if (statusDiseasePlanRequest.Action == "Status")
                {
                    res.Status = statusDiseasePlanRequest.Status;
                    await _repository.UpdateAsync(res);
                    return AppResponse.Success(statusDiseasePlanRequest, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
                }
                if (statusDiseasePlanRequest.Action == "Disease")
                {
                    res.Disease = statusDiseasePlanRequest.Disease;
                    await _repository.UpdateAsync(res);
                    return AppResponse.Success(statusDiseasePlanRequest, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);

                }
                if (statusDiseasePlanRequest.Action == "Plan")
                {
                    res.Plan = statusDiseasePlanRequest.Plan;
                    await _repository.UpdateAsync(res);
                    return AppResponse.Success(statusDiseasePlanRequest, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
                }
            }
            return AppResponse.Success(statusDiseasePlanRequest, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
        }
        public async Task<PagedResultDto<DiagnosisDto>> GetAllClientDiagnosis(PageFilterDto filter, int ClientId)
        {
            var dbList = await _repository.ListAsync(x => !x.IsDeleted && x.ClientId == ClientId);
            var mappedList = dbList.Adapt<List<DiagnosisDto>>();
            var recordCount = mappedList.Count;
            return filter.GetPage(mappedList, recordCount);
        }
        public async Task<AppResponse<DiagnosisDto>> GetClientDiagnosisById(int ClientDiagnosisId)
        {
            var diagnosis = await _repository.FirstOrDefaultAsync(x => x.ProgressNoteDiagnosisId == ClientDiagnosisId);

            if (diagnosis == null || diagnosis.IsDeleted)
            {
                return AppResponse.Fail<DiagnosisDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var diagnosisDto = diagnosis.Adapt<DiagnosisDto>();

            return AppResponse.Success(diagnosisDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }

        public async Task<AppResponse<string>> SetActiveInactiveDiagnosis(DiagnosisActiveDto request)
        {
            var data = await _repository.GetByIdAsync(request.ProgressNoteDiagnosisId);

            if (data != null)
            {
                data.IsActive = request.IsActive;
                await _repository.UpdateAsync(data);

                if (request.IsActive)
                {
                    return AppResponse.Success("", $"Diagnosis {CommonMessageTemplates.ActivatedSuccessfully}", HttpStatusCodes.OK);
                }
                else
                {
                    return AppResponse.Success("", $"Diagnosis {CommonMessageTemplates.DeactivatedSuccessfully}", HttpStatusCodes.OK);
                }
            }
            else
            {
                return AppResponse.Fail("", $"Diagnosis {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);
            }
        }
    }
}