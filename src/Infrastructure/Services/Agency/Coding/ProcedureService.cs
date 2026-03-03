using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Agency.Coding;
using App.Core.Models.Agency.Coding;
using App.Core.Models.Agency.Procedures;
using Dapper;
using Domain.Entities.Organization;
using Mapster;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency.Coding
{
    [TransientService]
    public class ProcedureService : IProcedureService
    {
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<Procedure> _repository;
        private readonly ILogger<ProcedureService> _logger;

        public ProcedureService(IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<Procedure> repository, ILogger<ProcedureService> logger
            , IDapperContext dapperContext)
        {

            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;
            _dapperContext = dapperContext;

        }

        public async Task<AppResponse<ProcedureRequestDto>> AddUpdateProcedure(ProcedureRequestDto ProcedureDtos)
        {
            if (ProcedureDtos.NewVisitTherapist == true || ProcedureDtos.NewVisitSpecialist == true)
            {
                using var connection = _dapperContext.CreateOrganizationConnection();
                var dbParams = new
                {
                    UserId = _currentUserService.UserId,
                    IpAddress = _currentUserService.IpAddress,
                    OrganizationId = ProcedureDtos.OrganizationId,
                    NewVisitTherapist = ProcedureDtos.NewVisitTherapist,
                    NewVisitSpecialist = ProcedureDtos.NewVisitSpecialist
                };

                var result = connection.QueryFirstOrDefaultAsync<dynamic>(
                                "usp_UpdateNewVisitFlags",
                                dbParams,
                                commandType: CommandType.StoredProcedure
                            ).Result;

            }
            //if (ProcedureDtos.NewVisitTherapist == true)
            //{
            //    //var checkNewVisitTherapist = await _repository
            //    //            .FirstOrDefaultAsync(x => x.OrganizationId == ProcedureDtos.OrganizationId && x.NewVisitTherapist == true && !x.IsDeleted);
            //    //if (checkNewVisitTherapist != null)
            //    //{
            //    //    checkNewVisitTherapist.NewVisitTherapist = false;
            //    //    checkNewVisitTherapist.LastModifiedBy = ProcedureDtos.OrganizationId;
            //    //    await _repository.UpdateAsync(checkNewVisitTherapist);

            //    //}
            //}
            //if (ProcedureDtos.NewVisitSpecialist == true)
            //{
            //    var checkNewVisitSpecialist = await _repository
            //                .FirstOrDefaultAsync(x => x.OrganizationId == ProcedureDtos.OrganizationId && x.NewVisitSpecialist == true && !x.IsDeleted);
            //    if (checkNewVisitSpecialist != null)
            //    {
            //        checkNewVisitSpecialist.NewVisitSpecialist = false;
            //        checkNewVisitSpecialist.LastModifiedBy = ProcedureDtos.OrganizationId;
            //        await _repository.UpdateAsync(checkNewVisitSpecialist);
            //    }
            //}
            if (ProcedureDtos.ProcedureAppointmentId == 0)
            {

                var documentVM = new ProcedureRequestDto();

                Procedure document = ProcedureDtos.Adapt<Procedure>();
                document.CreatedOn = DateTime.Now;

                await _repository.AddAsync(document);

                documentVM = document.Adapt<ProcedureRequestDto>();

                documentVM.ProcedureAppointmentId = document.ProcedureAppointmentId;

                return AppResponse.Success(documentVM, $"Procedure {CommonMessageTemplates.AddedSuccessfully}", HttpStatusCodes.OK);

            }
            else
            {
                Procedure entity = await _repository.FirstOrDefaultAsync(x => x.ProcedureAppointmentId == ProcedureDtos.ProcedureAppointmentId);
                ProcedureRequestDto document = entity.Adapt<ProcedureRequestDto>();

                if (entity != null)
                {
                    if (ProcedureDtos.IsDeleted)
                    {
                        entity.IsDeleted = true;
                        entity.IsActive = false;
                        await _repository.DeleteAsync(entity);
                        return AppResponse.Success(document, $"Procedure {CommonMessageTemplates.DeletedSuccessfully}", HttpStatusCodes.OK);
                    }
                    entity.ProcedureAppointmentId = ProcedureDtos.ProcedureAppointmentId;
                    entity.OrganizationId = ProcedureDtos.OrganizationId;
                    entity.ProcedureId = ProcedureDtos.ProcedureId;
                    entity.CPTCode = ProcedureDtos.CPTCode;
                    entity.Description = ProcedureDtos.Description;
                    entity.ServiceUnit = ProcedureDtos.ServiceUnit;
                    entity.Modifier = ProcedureDtos.Modifier;
                    entity.Fee = ProcedureDtos.Fee;
                    entity.PlaceOfServiceId = ProcedureDtos.PlaceOfServiceId;
                    entity.DefaultApptDurationId = ProcedureDtos.DefaultApptDurationId;
                    entity.ColorAssignedId = ProcedureDtos.ColorAssignedId;
                    entity.BillInsurance = ProcedureDtos.BillInsurance;
                    entity.AddOnCharge = ProcedureDtos.AddOnCharge;
                    entity.AllowableVisit = ProcedureDtos.AllowableVisit;
                    entity.PatientReminder = ProcedureDtos.PatientReminder;
                    entity.DefaultAsNextAppt = ProcedureDtos.DefaultAsNextAppt;
                    entity.TelehealthService = ProcedureDtos.TelehealthService;
                    entity.LaboratoryService = ProcedureDtos.LaboratoryService;
                    entity.Inactive = ProcedureDtos.Inactive;
                    entity.LastModifiedOn = DateTime.Now;
                    entity.ProgressNoteTypeId = ProcedureDtos.ProgressNoteTypeId;
                    entity.NewVisitSpecialist = ProcedureDtos.NewVisitSpecialist;
                    entity.NewVisitTherapist = ProcedureDtos.NewVisitTherapist;
                    entity.IsCancelNote = ProcedureDtos.IsCancelNote;

                    await _repository.UpdateAsync(entity);
                }

                return AppResponse.Success(document, $"Procedure {CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);
            }
        }

        public async Task<PagedResultDto<ProcedureResponseDto>> GetProcedureList(int OrgId, PageFilterDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                pageNumber = request.PageNumber,
                pageSize = request.PageSize,
                sortColumn = request.SortColumn,
                sortOrder = request.SortOrder,
                searchText = request.SearchText,
                OrganizationId = OrgId
            };

            var records = await connection.QueryAsync<ProcedureResponseDto>(
                "usp_admGetProcedureDetails",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataList = records.ToList();
            var dataBaseResponse = new PagedResultDto<ProcedureResponseDto>
            {
                //DataList = records.ToList(),  
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.total_record ?? 0,
            };
            return dataBaseResponse;

        }

        public async Task<AppResponse<ProcedureResponseDto>> GetProcedureById(int ProcedureAppointmentId)
        {

            var procedureDetail = await _repository
                .FirstOrDefaultAsync(x => x.ProcedureAppointmentId == ProcedureAppointmentId);

            ProcedureResponseDto model = null;
            model = procedureDetail.Adapt<ProcedureResponseDto>();

            if (procedureDetail == null)
                return AppResponse.Fail(model, $"Procedure {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);

            return AppResponse.Success(model, $"Procedure {CommonMessageTemplates.Found}", HttpStatusCodes.OK);
        }

    }
}
