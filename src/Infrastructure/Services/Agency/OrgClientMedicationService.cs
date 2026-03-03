using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Extensions;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.Medication;
using Domain.Entities.Patient;
using Domain.Entities.Progress;
using Mapster;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency
{
    [TransientService]
    public class OrgClientMedicationService : IOrgClientMedicationService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly IOrganizationRepository<ProgressNoteMedication> _repository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<OrgClientMedicationService> _logger;

        public OrgClientMedicationService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<ProgressNoteMedication> repository, ILogger<OrgClientMedicationService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;

        }
        public async Task<AppResponse<MedicationDto>> AddUpdateDeleteClientMedication(MedicationDto medicationDto)
        {
            ProgressNoteMedication orgClientAllergy = null;
            if (medicationDto.ProgressNoteMedicationId == 0)
            {
                var CheckClient = await _dbContext.Set<ClientInfo>().FindAsync(medicationDto.ClientId);
                if (CheckClient == null)
                {
                    return AppResponse.Success(medicationDto, CommonMessageTemplates.DoesNotExists, HttpStatusCodes.NotFound);
                }
                orgClientAllergy = new ProgressNoteMedication()
                {
                    ClientId = medicationDto.ClientId,
                    MedicineName = medicationDto.MedicineName,
                    MedicineStrength = medicationDto.MedicineStrength,
                    Directions = medicationDto.Directions,
                    LastOrderDate = medicationDto.LastOrderDate,
                    Quantity = medicationDto.Quantity,
                    Refills = medicationDto.Refills,
                    StatusId = medicationDto.StatusId,
                    PharmacyId = medicationDto.PharmacyId,
                    CreatedOn = DateTime.Now,
                    CreatedBy = 0,
                    CreatedIpAddress = _currentUserService.IpAddress,
                    IsActive = medicationDto.IsActive,
                    IsDeleted = medicationDto.IsDeleted
                };
                await _repository.AddAsync(orgClientAllergy);
                return AppResponse.Success(medicationDto, CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
            }
            else
            {
                orgClientAllergy = await _repository.FirstOrDefaultAsync(x => x.ProgressNoteMedicationId == medicationDto.ProgressNoteMedicationId);
                if (medicationDto.IsDeleted == true)
                {
                    await _repository.DeleteAsync(orgClientAllergy);
                    return AppResponse.Success(medicationDto, CommonMessageTemplates.DeletedSuccessfully, HttpStatusCodes.OK);
                }
                orgClientAllergy.ClientId = medicationDto.ClientId;
                orgClientAllergy.MedicineName = medicationDto.MedicineName;
                orgClientAllergy.MedicineStrength = medicationDto.MedicineStrength;
                orgClientAllergy.Directions = medicationDto.Directions;
                orgClientAllergy.LastOrderDate = medicationDto.LastOrderDate;
                orgClientAllergy.Quantity = medicationDto.Quantity;
                orgClientAllergy.Refills = medicationDto.Refills;
                orgClientAllergy.StatusId = medicationDto.StatusId;
                orgClientAllergy.PharmacyId = medicationDto.PharmacyId;
                orgClientAllergy.IsActive = medicationDto.IsActive;
                orgClientAllergy.IsDeleted = medicationDto.IsDeleted;

                await _repository.UpdateAsync(orgClientAllergy);
                return AppResponse.Success(medicationDto, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
            }
        }

        public async Task<PagedResultDto<MedicationDto>> GetAllClientMedication(PageFilterDto filter, int ClientId)
        {
            var dbList = await _repository.ListAsync(x => x.IsActive && !x.IsDeleted && x.ClientId == ClientId);
            var recordCount = dbList.Count;

            var paggedList = filter
                .GetPagedRecords(dbList.OrderByDescending(x => x.CreatedOn))
                .Select(x => x.Adapt<MedicationDto>())
                .ToList();

            return filter.GetPage(paggedList, recordCount);
        }

        public async Task<AppResponse<MedicationDto>> GetClientMedicationById(int ClientMedicationId)
        {
            var medication = await _repository.FirstOrDefaultAsync(x => x.ProgressNoteMedicationId == ClientMedicationId);

            if (medication == null || !medication.IsActive || medication.IsDeleted)
            {
                return AppResponse.Fail<MedicationDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var medicationDto = medication.Adapt<MedicationDto>();

            return AppResponse.Success(medicationDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
    }
}
