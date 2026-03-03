using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Agency.GroupAssignment;
using App.Core.Models.Agency.GroupAssignment;
using Dapper;
using Domain.Entities.Organization.GroupAssignment;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency.GroupAssignment
{
    [TransientService]
    public class GroupAssignmentService : IGroupAssignmentService
    {
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _organizationdbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<OrgGroupAssignment> _repository;
        private readonly ILogger<GroupAssignmentService> _logger;

        public GroupAssignmentService
        (
            IAppOrganizationDbContext dbContext,
            ICurrentUserService currentUserService,
            IOrganizationRepository<OrgGroupAssignment> repository,
            ILogger<GroupAssignmentService> logger,
            IDapperContext dapperContext
        )
        {
            _organizationdbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;
            _dapperContext = dapperContext;
        }

        public async Task<AppResponse<GroupAssignmentRequestDto>> AddUpdateGroupAssignment(GroupAssignmentRequestDto request)
        {
            using var transaction = _organizationdbContext.BeginTransaction();
            try
            {
                if (request.GroupAssignmentId == 0)
                {
                    OrgGroupAssignment addEntity = new OrgGroupAssignment
                    {
                        GroupId = request.GroupId,
                        GroupName = request.GroupName,
                        PrimaryProviderId = request.PrimaryProviderId,
                        SeconderyProviderId = request.SeconderyProviderId,
                        ApptDuration = request.ApptDuration,
                        CPTCode = request.CPTCode,
                        OrganizationId = request.OrganizationId,
                        MAX = request.MAX,
                        MIN = request.MIN,
                        LocationId = request.LocationId,
                        Description = request.Description,
                        Note = request.Note
                    };

                    await _repository.AddAsync(addEntity);
                    await _organizationdbContext.SaveChangesAsync();
                    #region Add AgencyPatientGroupEnrollment
                    if (!string.IsNullOrEmpty(request.ClientIds))
                    {
                        List<OrgPatientGroupEnrollment> AddClientEntity = new();
                        List<int> clientIdList = request.ClientIds.Split(',')
                                  .Select(int.Parse)
                                  .ToList();
                        if (clientIdList.Count > 0)
                        {
                            foreach (int clientId in clientIdList)
                            {
                                OrgPatientGroupEnrollment tempEntity = new OrgPatientGroupEnrollment
                                {
                                    PatientGroupEnrollmentId = 0,
                                    GroupAssignmentId = addEntity.GroupAssignmentId,
                                    ClientId = clientId,
                                };
                                AddClientEntity.Add(tempEntity);
                            }
                            _organizationdbContext.Set<OrgPatientGroupEnrollment>().AddRange(AddClientEntity);
                            await _organizationdbContext.SaveChangesAsync();
                        }
                        #endregion


                    }
                    transaction.Commit();
                    request.GroupAssignmentId = addEntity.GroupAssignmentId;
                    return AppResponse.Success(request, $"Group details {CommonMessageTemplates.AddedSuccessfully}", HttpStatusCodes.OK);
                }
                else if (request.GroupAssignmentId > 0)
                {
                    OrgGroupAssignment editEntity = await _repository.GetByIdAsync(request.GroupAssignmentId);
                    if (editEntity != null)
                    {
                        editEntity.GroupId = request.GroupId;
                        editEntity.GroupName = request.GroupName;
                        editEntity.PrimaryProviderId = request.PrimaryProviderId;
                        editEntity.SeconderyProviderId = request.SeconderyProviderId;
                        editEntity.ApptDuration = request.ApptDuration;
                        editEntity.CPTCode = request.CPTCode;
                        editEntity.OrganizationId = request.OrganizationId;
                        editEntity.MAX = request.MAX;
                        editEntity.MIN = request.MIN;
                        editEntity.LocationId = request.LocationId;
                        editEntity.Description = request.Description;
                        editEntity.Note = request.Note;

                        await _repository.UpdateAsync(editEntity);
                        await _organizationdbContext.SaveChangesAsync();
                    }

                    //get All client of group (deleted also)
                    var EnrolledClients = await _organizationdbContext.Set<OrgPatientGroupEnrollment>().Where(x => x.GroupAssignmentId == editEntity.GroupAssignmentId).ToListAsync();
                    #region Add Update AgencyPatientGroupEnrollment
                    if (!String.IsNullOrEmpty(request.ClientIds))
                    {
                        List<OrgPatientGroupEnrollment> AddClientEntity = new();
                        List<int> clientIdList = request.ClientIds.Split(',')
                                  .Select(int.Parse)
                                  .ToList();

                        //if (clientIdList.Count > 0)
                        //{
                        //    var EnrollClientToremove = EnrolledClients.Where(client => !clientIdList.Contains((int)client.ClientId)).ToList();
                        //    EnrollClientToremove.ForEach(client => client.IsDeleted = true);
                        //    foreach (var item in EnrolledClients)
                        //    {
                        //        if (!clientIdList.Contains((int)item.ClientId))
                        //        {
                        //            item.IsDeleted = true;
                        //        }
                        //    }

                        //}
                        if (clientIdList.Count > 0)
                        {
                            foreach (var item in EnrolledClients)
                            {
                                if (!clientIdList.Contains((int)item.ClientId))
                                {
                                    item.IsDeleted = true;
                                    item.IsActive = false;
                                }
                            }
                            _organizationdbContext.Set<OrgPatientGroupEnrollment>().UpdateRange(EnrolledClients);
                            _organizationdbContext.SaveChanges();
                            foreach (int clientId in clientIdList)
                            {
                                //check client is added allready
                                if (EnrolledClients.Count > 0)
                                {
                                    var client = EnrolledClients.Where(x => x.ClientId == clientId).FirstOrDefault();
                                    //If client found then check for delete 
                                    if (client != null)
                                    {
                                        if (client.IsDeleted)
                                        {
                                            client.IsDeleted = false;
                                        }
                                    }
                                    else
                                    {
                                        OrgPatientGroupEnrollment tempEntity = new OrgPatientGroupEnrollment
                                        {
                                            PatientGroupEnrollmentId = 0,
                                            GroupAssignmentId = editEntity.GroupAssignmentId,
                                            ClientId = clientId,
                                        };
                                        AddClientEntity.Add(tempEntity);
                                    }
                                }

                            }


                            _organizationdbContext.Set<OrgPatientGroupEnrollment>().AddRange(AddClientEntity);
                            await _organizationdbContext.SaveChangesAsync();
                        }
                    }
                    #endregion
                    transaction.Commit();
                    return AppResponse.Success(request, $"Group details {CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);
                }
                else
                {
                    return AppResponse.Fail<GroupAssignmentRequestDto>(null, $"Group details {CommonMessageTemplates.NotFound}", HttpStatusCodes.BadRequest);
                }
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return AppResponse.Fail<GroupAssignmentRequestDto>(null, ex.Message, HttpStatusCodes.InternalServerError);
            }
        }
        public async Task<PagedResultDto<GroupAssignmentResponseDto>> GetAllGroupAssignment(GroupAssignmentFilterDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                OrganizationId = request.OrganizationId,
                GroupName = request.GroupName,
                GroupId = request.GroupId,
                ProviderId = request.ProviderId,
                LocationId = request.LocationId,
                IsActive = request.IsActive,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                SortColumn = request.SortColumn ?? "groupassignmentid",
                SortOrder = request.SortOrder ?? "DESC"
            };


            var records = await connection.QueryAsync<GroupAssignmentResponseDto>(
                "usp_GetAllOrgGroupAssignment",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataList = records.ToList();
            var dataBaseResponse = new PagedResultDto<GroupAssignmentResponseDto>
            {
                //DataList = records.ToList(),  
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.TotalRecords ?? 0,
            };
            return dataBaseResponse;
        }
        public async Task<AppResponse<GroupAssignmentResponse>> GetGroupAssignmmentById(int Id)
        {
            var response = new GroupAssignmentResponse();
            try
            {
                response = await _organizationdbContext.Set<OrgGroupAssignment>().Where(x => x.GroupAssignmentId == Id).Select(y => new GroupAssignmentResponse
                {
                    GroupAssignmentId = y.GroupAssignmentId,
                    GroupId = y.GroupId,
                    GroupName = y.GroupName,
                    PrimaryProviderId = y.PrimaryProviderId,
                    SeconderyProviderId = y.SeconderyProviderId,
                    CPTCode = y.CPTCode,
                    MIN = y.MIN,
                    MAX = y.MAX,
                    ApptDuration = y.ApptDuration,
                    LocationId = y.LocationId,
                    Description = y.Description,
                    Note = y.Note,
                    OrganizationId = y.OrganizationId
                }).FirstOrDefaultAsync();
                if (response != null)
                {
                    var clientIds = await _organizationdbContext
                                   .Set<OrgPatientGroupEnrollment>()
                                   .Where(x => x.GroupAssignmentId == response.GroupAssignmentId && !x.IsDeleted)
                                   .Select(x => x.ClientId)
                                   .ToListAsync();

                    response.ClientIds = "[" + string.Join(",", clientIds.Select(id => id.ToString() ?? "null")) + "]";

                    return AppResponse.Success(response, $"{CommonMessageTemplates.Found}", HttpStatusCodes.OK);
                }
                else
                {
                    return AppResponse.Success(response, $"{CommonMessageTemplates.NotFound}", HttpStatusCodes.BadRequest);
                }

            }
            catch (Exception ex)
            {
                return AppResponse.Success(response, ex.Message, HttpStatusCodes.InternalServerError);
            }
        }
        public async Task<AppResponse<string>> ActiveInactiveGroupAssignmment(GroupAssignmentActiveDto request)
        {
            try
            {
                var dbGroupAssignment = await _organizationdbContext.Set<OrgGroupAssignment>().FindAsync(request.Id);
                if (dbGroupAssignment != null)
                {
                    dbGroupAssignment.IsActive = request.IsActive;
                    await _organizationdbContext.SaveChangesAsync();
                    return AppResponse.Success("Success", $"{CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);
                }
                else
                {
                    return AppResponse.Fail("Error", $"{CommonMessageTemplates.NotFound}", HttpStatusCodes.BadRequest);
                }

            }
            catch (Exception ex)
            {

                return AppResponse.Fail("Error", $"An error occurred: {ex.Message}", HttpStatusCodes.InternalServerError);
            }
        }
        public async Task<AppResponse<string>> DeleteGroupAssignmment(GroupAssignmentActiveDto request)
        {
            try
            {
                var dbGroupAssignment = await _organizationdbContext.Set<OrgGroupAssignment>().FindAsync(request.Id);
                if (dbGroupAssignment != null)
                {
                    dbGroupAssignment.IsActive = false;
                    dbGroupAssignment.IsDeleted = true;
                    _organizationdbContext.Set<OrgGroupAssignment>().Remove(dbGroupAssignment);
                    await _organizationdbContext.SaveChangesAsync();

                    return AppResponse.Success("Success", $"{CommonMessageTemplates.DeletedSuccessfully}", HttpStatusCodes.OK);
                }
                else
                {
                    return AppResponse.Fail("Error", $"{CommonMessageTemplates.NotFound}", HttpStatusCodes.BadRequest);
                }

            }
            catch (Exception ex)
            {
                return AppResponse.Fail("Error", $"An error occurred: {ex.Message}", HttpStatusCodes.InternalServerError);
            }
        }

        //Enrollment
        public async Task<AppResponse<string>> AddUpdateEnrollement(EnrollmentRequestDto request)
        {
            try
            {

                var clientIdList = request.ClientIds
                     .Trim('[', ']')
                     .Split(',')
                     .Select(int.Parse)
                     .ToList();

                if (clientIdList.Count == 1 && (request.StartDate != null || request.EndDate != null))
                {
                    var clientId = clientIdList[0];

                    var existingEnrollment = await _organizationdbContext.Set<OrgPatientGroupEnrollment>()
                        .FirstOrDefaultAsync(e => e.GroupAssignmentId == request.GroupId
                                                  && e.ClientId == clientId
                                                  && !e.IsDeleted);

                    if (existingEnrollment != null)
                    {
                        existingEnrollment.StartDate = request.StartDate ?? existingEnrollment.StartDate;
                        existingEnrollment.EndDate = request.EndDate ?? existingEnrollment.EndDate;

                        _organizationdbContext.Set<OrgPatientGroupEnrollment>().Update(existingEnrollment);
                        await _organizationdbContext.SaveChangesAsync();
                    }
                }
                else if (request.id == 0 && request.StartDate == null && request.EndDate == null)
                {
                    // Retrieve existing client IDs that match the group assignment and are not deleted
                    var existingClients = await _organizationdbContext.Set<OrgPatientGroupEnrollment>()
                        .Where(e => e.GroupAssignmentId == request.GroupId
                                    && clientIdList.Contains(e.ClientId)
                                    && !e.IsDeleted)
                        .Select(e => e.ClientId)
                        .ToListAsync();

                    // Determine which client IDs to add (those not already enrolled)
                    var newClientIds = clientIdList.Except(existingClients).ToList();

                    if (newClientIds.Any())
                    {
                        // Create new enrollments for the client IDs that do not exist
                        var newEnrollments = newClientIds.Select(clientId => new OrgPatientGroupEnrollment
                        {
                            GroupAssignmentId = request.GroupId,
                            ClientId = clientId,
                            StartDate = request.StartDate,
                            EndDate = request.EndDate,
                        }).ToList();

                        // Add new enrollments to the context
                        await _organizationdbContext.Set<OrgPatientGroupEnrollment>().AddRangeAsync(newEnrollments);
                        await _organizationdbContext.SaveChangesAsync();
                    }
                }

                return AppResponse.Success("Success", "Enrollment added/updated successfully.", HttpStatusCodes.OK);
            }
            catch (Exception ex)
            {
                return AppResponse.Fail("Error", $"An error occurred: {ex.Message}", HttpStatusCodes.InternalServerError);
            }

        }

        public async Task<AppResponse<string>> DeleteEnrollment(EnrollmentActiveDto enrollmentActiveDto)
        {
            try
            {
                var enrollment = await _organizationdbContext.Set<OrgPatientGroupEnrollment>()
                    .FirstOrDefaultAsync(e => e.GroupAssignmentId == enrollmentActiveDto.GroupId && e.ClientId == enrollmentActiveDto.ClientId && e.PatientGroupEnrollmentId == enrollmentActiveDto.EnrollmentId);

                if (enrollment != null)
                {
                    enrollment.IsDeleted = true;

                    _organizationdbContext.Set<OrgPatientGroupEnrollment>().Remove(enrollment);
                    await _organizationdbContext.SaveChangesAsync();

                    return AppResponse.Success("Success", $"{CommonMessageTemplates.DeletedSuccessfully}", HttpStatusCodes.OK);
                }
                else
                {
                    return AppResponse.Fail("Error", $"{CommonMessageTemplates.NotFound}", HttpStatusCodes.BadRequest);
                }
            }
            catch (Exception ex)
            {
                return AppResponse.Fail("Error", $"An error occurred: {ex.Message}", HttpStatusCodes.InternalServerError);
            }
        }

        public async Task<PagedResultDto<EnrollementResponseDto>> GetAllEnrollement(EnrollmentFilterDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                GroupId = request.GroupId,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                SortColumn = request.SortColumn ?? "patientgroupenrollmentId",
                SortOrder = request.SortOrder ?? "DESC",
                type = request.type
            };

            var result = (
            await connection.QueryAsync<EnrollementResponseDto>
            (
               "usp_GetAllOrgGroupEnrollment",
               dbParams,
                commandType: CommandType.StoredProcedure
            )
        ).AsList<EnrollementResponseDto>();

            var response = new PagedResultDto<EnrollementResponseDto>
            {
                Records = result,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = result.FirstOrDefault()?.TotalRecords ?? 0,
            };
            return response;

        }
    }
}
