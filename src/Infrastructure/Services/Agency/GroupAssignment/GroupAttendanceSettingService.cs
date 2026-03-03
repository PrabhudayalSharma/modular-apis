using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Agency.GroupAssignment;
using App.Core.Models.Agency.GroupAssignment;
using Dapper;
using Domain.Entities.Organization.GroupAssignment;
using Domain.Entities.Patient;
using Mapster;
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
    public class GroupAttendanceSettingService : IGroupAttendanceSettingService
    {
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _organizationdbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<OrgGroupAssignment> _repository;
        private readonly ILogger<GroupAssignmentService> _logger;

        public GroupAttendanceSettingService(IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<OrgGroupAssignment> repository, ILogger<GroupAssignmentService> logger
            , IDapperContext dapperContext)
        {

            _organizationdbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;
            _dapperContext = dapperContext;

        }

        public async Task<AppResponse<AttendanceSettingRequestDto>> AddUpdateGroupAttendance(AttendanceSettingRequestDto request)
        {
            try
            {
                if (request.GroupAttendanceSettingId == 0)
                {
                    var checkGroup = await _organizationdbContext.Set<OrgGroupAssignment>().FindAsync(request.GroupAssessmentId);
                    if (checkGroup == null)
                    {
                        return AppResponse.Fail(request, $"{GroupAppointmentAttendeesResponce.GroupAttendanceSettingGroupNotFound}", HttpStatusCodes.BadRequest);
                    }
                    else
                    {
                        OrgGroupAttendanceSetting addEntity = request.Adapt<OrgGroupAttendanceSetting>();

                        if (addEntity != null)
                        {
                            await _organizationdbContext.Set<OrgGroupAttendanceSetting>().AddAsync(addEntity);
                            await _organizationdbContext.SaveChangesAsync();

                            request.GroupAttendanceSettingId = addEntity.GroupAttendanceSettingId;
                            return AppResponse.Success(request, $"{GroupAppointmentAttendeesResponce.GroupAttendanceAdded}", HttpStatusCodes.OK);
                        }

                        return AppResponse.Fail(request, $"{CommonMessageTemplates.SomethingWentWrong}", HttpStatusCodes.BadRequest);
                    }
                }
                else
                {
                    var dbEntity = await _organizationdbContext.Set<OrgGroupAttendanceSetting>()
                        .Where(x => x.GroupAttendanceSettingId == request.GroupAttendanceSettingId
                        && !x.IsDeleted && x.IsActive)
                        .FirstOrDefaultAsync();
                    if (dbEntity != null)
                    {

                        dbEntity.GroupAssessmentId = request.GroupAssessmentId;
                        dbEntity.Label = request.Label;
                        dbEntity.SystemStatus = request.SystemStatus;
                        dbEntity.PrimaryCode = request.PrimaryCode;
                        dbEntity.CPTCode = request.CPTCode;
                        dbEntity.Charge = request.Charge;
                        dbEntity.Unit = request.Unit;
                        dbEntity.ServiceUnit = request.ServiceUnit;
                        dbEntity.Modifier = request.Modifier;
                        dbEntity.AddOnCode = request.AddOnCode;
                        dbEntity.AddOnCPTCode = request.AddOnCPTCode;
                        dbEntity.AddOnCharge = request.AddOnCharge;
                        dbEntity.AddOnUnit = request.AddOnUnit;
                        dbEntity.AddOnServiceUnit = request.AddOnServiceUnit;
                        dbEntity.AddOnModifier = request.AddOnModifier;
                        dbEntity.NoteTemplate = request.NoteTemplate;

                        _organizationdbContext.Set<OrgGroupAttendanceSetting>().Update(dbEntity);
                        await _organizationdbContext.SaveChangesAsync();

                        return AppResponse.Success(request, $"{GroupAppointmentAttendeesResponce.GroupAttendanceUpdated}", HttpStatusCodes.OK);
                    }
                    else
                    {
                        return AppResponse.Fail(request, $"{GroupAppointmentAttendeesResponce.GroupAttendanceSettingGroupNotFound}", HttpStatusCodes.BadRequest);
                    }
                }
            }
            catch (Exception ex)
            {
                return AppResponse.Fail(request, ex.Message, HttpStatusCodes.InternalServerError);
            }
        }

        public async Task<PagedResultDto<AttendanceSettingResponseDto>> GetAllGroupAttendance(PageFilterDto request, int groupAssesmentId)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                GroupAssesmentId = groupAssesmentId,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                SearchText = request.SearchText,
                SortColumn = request.SortColumn ?? "groupassignmentid",
                SortOrder = request.SortOrder ?? "DESC"
            };


            var records = await connection.QueryAsync<AttendanceSettingResponseDto>(
                "usp_GetAllOrgGroupAttendace",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataList = records.ToList();
            var dataBaseResponse = new PagedResultDto<AttendanceSettingResponseDto>
            {
                //DataList = records.ToList(),  
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.TotalRecords ?? 0,
            };
            return dataBaseResponse;
        }
        public async Task<AppResponse<AttendanceSettingResponseDto>> GetAttendanceSettingById(int groupAttendanceSettingId)
        {
            var response = new AttendanceSettingResponseDto();
            try
            {
                response = await _organizationdbContext.Set<OrgGroupAttendanceSetting>().Where(x => x.GroupAttendanceSettingId == groupAttendanceSettingId)
                    .Select(x => new AttendanceSettingResponseDto
                    {
                        GroupAttendanceSettingId = x.GroupAttendanceSettingId,
                        GroupAssessmentId = x.GroupAssessmentId,
                        Label = x.Label,
                        SystemStatus = x.SystemStatus,
                        PrimaryCode = x.PrimaryCode,
                        CPTCode = x.CPTCode,
                        Charge = x.Charge,
                        Unit = x.Unit,
                        ServiceUnit = x.ServiceUnit,
                        Modifier = x.Modifier,
                        AddOnCode = x.AddOnCode,
                        AddOnCPTCode = x.AddOnCPTCode,
                        AddOnCharge = x.AddOnCharge,
                        AddOnUnit = x.AddOnUnit,
                        AddOnServiceUnit = x.AddOnServiceUnit,
                        AddOnModifier = x.AddOnModifier,
                        NoteTemplate = x.NoteTemplate,
                    }).FirstOrDefaultAsync();
                if (response != null)
                {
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
        public async Task<AppResponse<string>> SetActiveInactiveAttendace(ActiveInactiveDto request)
        {
            try
            {
                var dbAttendanceSetting = await _organizationdbContext.Set<OrgGroupAttendanceSetting>().FindAsync(request.Id);
                if (dbAttendanceSetting != null)
                {
                    dbAttendanceSetting.IsActive = request.IsActive;
                    _organizationdbContext.Set<OrgGroupAttendanceSetting>().Update(dbAttendanceSetting);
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
        public async Task<AppResponse<string>> DeleteGroupAttendance(ActiveInactiveDto request)
        {
            try
            {
                var dbAttendanceSetting = await _organizationdbContext.Set<OrgGroupAttendanceSetting>().FindAsync(request.Id);
                if (dbAttendanceSetting != null)
                {
                    dbAttendanceSetting.IsActive = false;
                    dbAttendanceSetting.IsDeleted = true;
                    _organizationdbContext.Set<OrgGroupAttendanceSetting>().Update(dbAttendanceSetting);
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

        //GROUP APPOINTMENT ATTENDEES
        public async Task<AppResponse<string>> AddUpdateGroupAppointmentAttendees(List<GroupAppointmentAttendeesDto> request)
        {
            try
            {
                var ListOfAddRecods = new List<OrgGroupRecordAttendance>();
                var ListOfUpdateRecods = new List<OrgGroupRecordAttendance>();
                var IsErrorInUpdatingSomeRecord = false;
                var IsRecordAddedOrUpdated = false;
                var ListOfAppointment = new List<ClientAppointments>();

                foreach (var data in request)
                {
                    if (data.GroupRecordAttendanceId == 0)
                    {
                        if (data.AppointmentId == 0 || data.GroupAssignmentId == 0)
                        {
                            return AppResponse.Fail("Error", $"{GroupAppointmentAttendeesResponce.GroupOrAppointmentNotFound}", HttpStatusCodes.BadRequest);
                        }
                        var temp = new OrgGroupRecordAttendance
                        {
                            GroupRecordAttendanceId = 0,
                            ClientId = (int)data.ClientId,
                            AttendanceStatusId = data.AttendanceStatusId == 0 ? null : data.AttendanceStatusId,
                            StartDate = data.StartDate,
                            EndDate = data.EndDate,
                            GroupAssignmentId = data.GroupAssignmentId,
                            AppointmentId = data.AppointmentId,
                        };
                        //AttendanceStatusId is PK in AgencyGroupAttendanceSetting from that we get procedure table id
                        if (data.AttendanceStatusId != null && data.AttendanceStatusId > 0)
                        {
                            var attendanceSetting = await _organizationdbContext.Set<OrgGroupAttendanceSetting>().Where(x => x.GroupAttendanceSettingId == data.AttendanceStatusId).FirstOrDefaultAsync();
                            if (attendanceSetting != null && attendanceSetting.PrimaryCode > 0)
                            {
                                temp.CPTCode = attendanceSetting.CPTCode;
                                temp.Charge = attendanceSetting.Charge;
                                temp.Unit = attendanceSetting.Unit;
                                temp.ServiceUnit = attendanceSetting.ServiceUnit;
                                temp.Modifier = attendanceSetting.Modifier;
                                temp.AddOnCPTCode = attendanceSetting.AddOnCPTCode;
                                temp.AddOnCharge = attendanceSetting.AddOnCharge;
                                temp.AddOnUnit = attendanceSetting.AddOnUnit;
                                temp.AddOnServiceUnit = attendanceSetting.AddOnServiceUnit;
                                temp.AddOnModifier = attendanceSetting.AddOnModifier;
                            }
                        }

                        ListOfAddRecods.Add(temp);
                    }
                    else
                    {
                        var dbEntity = await _organizationdbContext.Set<OrgGroupRecordAttendance>().FindAsync(data.GroupRecordAttendanceId);
                        if (dbEntity != null)
                        {
                            dbEntity.AttendanceStatusId = data.AttendanceStatusId == 0 ? null : data.AttendanceStatusId;

                            if (data.AttendanceStatusId != null && data.AttendanceStatusId > 0)
                            {
                                var attendanceSetting = await _organizationdbContext.Set<OrgGroupAttendanceSetting>().Where(x => x.GroupAttendanceSettingId == data.AttendanceStatusId).FirstOrDefaultAsync();
                                if (attendanceSetting != null && attendanceSetting.PrimaryCode > 0)
                                {
                                    dbEntity.CPTCode = attendanceSetting.CPTCode;
                                    dbEntity.Charge = attendanceSetting.Charge;
                                    dbEntity.Unit = attendanceSetting.Unit;
                                    dbEntity.ServiceUnit = attendanceSetting.ServiceUnit;
                                    dbEntity.Modifier = attendanceSetting.Modifier;
                                    dbEntity.AddOnCPTCode = attendanceSetting.AddOnCPTCode;
                                    dbEntity.AddOnCharge = attendanceSetting.AddOnCharge;
                                    dbEntity.AddOnUnit = attendanceSetting.AddOnUnit;
                                    dbEntity.AddOnServiceUnit = attendanceSetting.AddOnServiceUnit;
                                    dbEntity.AddOnModifier = attendanceSetting.AddOnModifier;
                                }
                            }
                            //update when user select empty option
                            else if (data.AttendanceStatusId == 0 || data.AttendanceStatusId == null)
                            {
                                dbEntity.CPTCode = "";
                                dbEntity.Charge = 0;
                                dbEntity.Unit = "";
                                dbEntity.ServiceUnit = "";
                                dbEntity.Modifier = "";
                                dbEntity.AddOnCPTCode = "";
                                dbEntity.AddOnCharge = 0;
                                dbEntity.AddOnUnit = "";
                                dbEntity.AddOnServiceUnit = "";
                                dbEntity.AddOnModifier = "";
                            }
                            ListOfUpdateRecods.Add(dbEntity);
                        }
                        else
                        {
                            IsErrorInUpdatingSomeRecord = true;
                        }
                    }
                }
                if (ListOfAddRecods != null && ListOfAddRecods.Count > 0)
                {
                    await _organizationdbContext.Set<OrgGroupRecordAttendance>().AddRangeAsync(ListOfAddRecods);
                    await _organizationdbContext.SaveChangesAsync();
                    IsRecordAddedOrUpdated = true;
                }
                if (ListOfUpdateRecods != null && ListOfUpdateRecods.Count > 0)
                {
                    _organizationdbContext.Set<OrgGroupRecordAttendance>().UpdateRange(ListOfUpdateRecods);
                    await _organizationdbContext.SaveChangesAsync();
                    IsRecordAddedOrUpdated = true;
                }
                if (IsRecordAddedOrUpdated)
                {
                    return AppResponse.Success("Success", $"{GroupAppointmentAttendeesResponce.Change}", HttpStatusCodes.OK);
                }
                if (IsErrorInUpdatingSomeRecord)
                {
                    return AppResponse.Fail("Error", $"{GroupAppointmentAttendeesResponce.ErrorInUpdate}", HttpStatusCodes.BadRequest);

                }
                return AppResponse.Fail("Error", $"{GroupAppointmentAttendeesResponce.ErrorInUpdate}", HttpStatusCodes.BadRequest);

            }
            catch (Exception ex)
            {
                return AppResponse.Fail("Error", $"An error occurred: {ex.Message}", HttpStatusCodes.InternalServerError);
            }
        }

        public async Task<PagedResultDto<AttendeeResponseDto>> GetGroupAppointmentAttendees(AttendeeFilterDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                AppointmentId = request.AppointmentId,
                GroupAssignmentId = request.GroupAssignmentId,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                SearchText = request.SearchText,
                SortColumn = request.SortColumn ?? "grouprecordattendanceid",
                SortOrder = request.SortOrder ?? "DESC"
            };


            var records = await connection.QueryAsync<AttendeeResponseDto>(
                "[usp_GetAllGroupAppt_Attendees]",
                dbParams,
                commandType: CommandType.StoredProcedure
            );
            var response = new PagedResultDto<AttendeeResponseDto>
            {
                //DataList = records.ToList(),  
                Records = records.ToList(),
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = records.ToList().FirstOrDefault()?.TotalRecords ?? 0,
            };
            return response;

            //var dataList = records.ToList();
            ////check if attendance is available  or not
            //if (dataList != null && dataList.Count > 0)
            //{
            //    var response = new PagedResultDto<AttendeeResponseDto>
            //    {
            //        //DataList = records.ToList(),  
            //        Records = dataList,
            //        PageNumber = request.PageNumber,
            //        PageSize = request.PageSize,
            //        TotalRecords = dataList.FirstOrDefault()?.TotalRecords ?? 0,
            //    };
            //    return response;
            //    //response.IsFoundAttendee = true;
            //}
            //get attendance from enrollment table
            //else
            //{
            //    var appointment = await _organizationdbContext.Set<ClientAppointments>().FindAsync(request.AppointmentId);

            //    var EnrollParams = new
            //    {
            //        AppointmentId = request.AppointmentId,
            //        StartDate = appointment.StartTime,
            //        EndDate = appointment.EndTime,
            //        GroupAssignmentId = request.GroupAssignmentId,
            //        PageNumber = request.PageNumber,
            //        PageSize = request.PageSize,
            //        SearchText = request.SearchText,
            //        SortColumn = request.SortColumn ?? "patientgroupenrollmentid",
            //        SortOrder = request.SortOrder ?? "DESC"
            //    };


            //    var enroll = await connection.QueryAsync<AttendeeResponseDto>(
            //        "[usp_GetAllGroupApptEnroll_Attendees]",
            //        EnrollParams,
            //        commandType: CommandType.StoredProcedure
            //    );

            //    var enrollList = enroll.ToList();

            //    var response = new PagedResultDto<AttendeeResponseDto>
            //    {
            //        //DataList = records.ToList(),  
            //        Records = enrollList,
            //        PageNumber = request.PageNumber,
            //        PageSize = request.PageSize,
            //        TotalRecords = dataList.FirstOrDefault()?.TotalRecords ?? 0,
            //    };
            //    return response;
            //}
        }
    }
}
