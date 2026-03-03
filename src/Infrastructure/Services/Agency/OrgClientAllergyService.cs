using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Extensions;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.Allergy;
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
    public class OrgClientAllergyService : IOrgClientAllergyService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly IOrganizationRepository<ProgressNoteAllergy> _repository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<OrgClientAllergyService> _logger;

        public OrgClientAllergyService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<ProgressNoteAllergy> repository, ILogger<OrgClientAllergyService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;

        }
        public async Task<AppResponse<AllergyDto>> AddUpdateDeleteClientAllergy(AllergyDto allergyDto)
        {
            ProgressNoteAllergy orgClientAllergy = null;
            if (allergyDto.ProgressNoteAllergyId == 0)
            {
                var CheckClient = await _dbContext.Set<ClientInfo>().FindAsync(allergyDto.ClientId);
                if (CheckClient == null)
                {
                    return AppResponse.Success(allergyDto, CommonMessageTemplates.DoesNotExists, HttpStatusCodes.NotFound);
                }
                orgClientAllergy = new ProgressNoteAllergy()
                {
                    AssessmentId = allergyDto.AssessmentId,
                    ClientId = allergyDto.ClientId,
                    AllergyName = allergyDto.AllergyName,
                    AllergyReactionId = allergyDto.AllergyReactionId,
                    statusId = allergyDto.statusId,
                    CreatedOn = DateTime.Now,
                    CreatedBy = 0,
                    CreatedIpAddress = _currentUserService.IpAddress,
                    IsActive = allergyDto.IsActive,
                    IsDeleted = allergyDto.IsDeleted
                };
                await _repository.AddAsync(orgClientAllergy);
                return AppResponse.Success(allergyDto, CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
            }
            else
            {
                orgClientAllergy = await _repository.FirstOrDefaultAsync(x => x.ProgressNoteAllergyId == allergyDto.ProgressNoteAllergyId);
                if (allergyDto.IsDeleted == true)
                {
                    await _repository.DeleteAsync(orgClientAllergy);
                    return AppResponse.Success(allergyDto, CommonMessageTemplates.DeletedSuccessfully, HttpStatusCodes.OK);
                }
                orgClientAllergy.AssessmentId = allergyDto.AssessmentId;
                orgClientAllergy.ClientId = allergyDto.ClientId;
                orgClientAllergy.AllergyName = allergyDto.AllergyName;
                orgClientAllergy.AllergyReactionId = allergyDto.AllergyReactionId;
                orgClientAllergy.statusId = allergyDto.statusId;
                orgClientAllergy.IsActive = allergyDto.IsActive;
                orgClientAllergy.IsDeleted = allergyDto.IsDeleted;

                await _repository.UpdateAsync(orgClientAllergy);
                return AppResponse.Success(allergyDto, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
            }
        }

        public async Task<PagedResultDto<AllergyDto>> GetAllClientAllergy(PageFilterDto filter, int ClientId)
        {
            var dbList = await _repository.ListAsync(x => !x.IsDeleted && x.ClientId == ClientId);
            var mappedList = dbList.Adapt<List<AllergyDto>>();
            var recordCount = mappedList.Count;
            return filter.GetPage(mappedList, recordCount);
        }

        public async Task<AppResponse<AllergyDto>> GetClientAllergyById(int clientAllergyId)
        {
            var allergy = await _repository.FirstOrDefaultAsync(x => x.ProgressNoteAllergyId == clientAllergyId);

            if (allergy == null || allergy.IsDeleted)
            {
                return AppResponse.Fail<AllergyDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var allergyDto = allergy.Adapt<AllergyDto>();

            return AppResponse.Success(allergyDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }

        public async Task<AppResponse<string>> SetActiveInactiveAllergy(AllergyActiveDto request)
        {
            var data = await _repository.GetByIdAsync(request.ProgressNoteAllergyId);

            if (data != null)
            {
                data.IsActive = request.IsActive;
                await _repository.UpdateAsync(data);

                if (request.IsActive)
                {
                    return AppResponse.Success("", $"Allergy {CommonMessageTemplates.ActivatedSuccessfully}", HttpStatusCodes.OK);
                }
                else
                {
                    return AppResponse.Success("", $"Allergy {CommonMessageTemplates.DeactivatedSuccessfully}", HttpStatusCodes.OK);
                }
            }
            else
            {
                return AppResponse.Fail("", $"Allergy {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);
            }
        }
    }
}
