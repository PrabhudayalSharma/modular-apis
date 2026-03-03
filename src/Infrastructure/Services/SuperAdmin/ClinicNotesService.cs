using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Extensions;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.SuperAdmin.ClinicNotes;
using Domain.Entities.SuperAdmin;
using Mapster;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.SuperAdmin
{
    [TransientService]
    public class ClinicNotesService : IClinicNotesService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppMasterDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMasterRepository<ClinicNotes> _repository;
        private readonly ILogger<ClinicNotesService> _logger;

        public ClinicNotesService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppMasterDbContext dbContext, ICurrentUserService currentUserService,
             IMasterRepository<ClinicNotes> repository, ILogger<ClinicNotesService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;

        }
        public async Task<AppResponse<ClinicNotesDto>> AddUpdateDeleteClinicNotes(ClinicNotesDto clinicNotesDto)
        {
            ClinicNotes clinicNotes = null;
            if (clinicNotesDto.ClinicNotesId == 0)
            {
                clinicNotes = new ClinicNotes
                {
                    ClinicNotestTitle = clinicNotesDto.ClinicNotestTitle,
                    ClinicNotestDetails = clinicNotesDto.ClinicNotestDetails,
                    SuperAdminLoginId = clinicNotesDto.SuperAdminLoginId,
                    OrganizationId = clinicNotesDto.OrganizationId,
                    CreatedOn = DateTime.Now,
                    CreatedBy = 0,
                    CreatedIpAddress = _currentUserService.IpAddress,
                    IsActive = clinicNotesDto.IsActive,
                    IsDeleted = clinicNotesDto.IsDeleted
                };

                await _repository.AddAsync(clinicNotes);
                return AppResponse.Success(clinicNotesDto, CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
            }
            else
            {
                clinicNotes = await _repository.FirstOrDefaultAsync(x => x.ClinicNotesId == clinicNotesDto.ClinicNotesId);
                if (clinicNotesDto.IsDeleted == true)
                {
                    await _repository.DeleteAsync(clinicNotes);
                    return AppResponse.Success(clinicNotesDto, CommonMessageTemplates.DeletedSuccessfully, HttpStatusCodes.OK);
                }

                clinicNotes.ClinicNotestTitle = clinicNotesDto.ClinicNotestTitle;
                clinicNotes.ClinicNotestDetails = clinicNotesDto.ClinicNotestDetails;
                clinicNotes.SuperAdminLoginId = clinicNotesDto.SuperAdminLoginId;
                clinicNotes.OrganizationId = clinicNotesDto.OrganizationId;
                clinicNotes.IsActive = clinicNotesDto.IsActive;
                clinicNotes.IsDeleted = clinicNotesDto.IsDeleted;

                await _repository.UpdateAsync(clinicNotes);
                return AppResponse.Success(clinicNotesDto, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);

            }
        }

        public async Task<PagedResultDto<ClinicNotesResponceDto>> GetAllClinicNotesByOrgId(int OrgId, PageFilterDto request)
        {
            PagedResultDto<ClinicNotesResponceDto> Notes = new PagedResultDto<ClinicNotesResponceDto>();
            var data = await _repository.ListAsync(x => x.OrganizationId == OrgId && !x.IsDeleted);

            var recordCount = data.Count;

            var paggedList = request.GetPagedRecords(data.OrderByDescending(x => x.CreatedOn))
                .Select(x => x.Adapt<ClinicNotesResponceDto>())
                .ToList();

            return request.GetPage(paggedList, recordCount);

        }

        public async Task<AppResponse<ClinicNotesResponceDto>> GetClinicNotesById(int clinicNotesId)
        {
            var clinicNotes = await _repository.FirstOrDefaultAsync(x => x.ClinicNotesId == clinicNotesId);

            if (clinicNotes == null || !clinicNotes.IsActive || clinicNotes.IsDeleted)
            {
                return AppResponse.Fail<ClinicNotesResponceDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var clinicNoteDto = clinicNotes.Adapt<ClinicNotesResponceDto>();

            return AppResponse.Success(clinicNoteDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
    }
}
