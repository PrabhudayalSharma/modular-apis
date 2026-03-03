using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Agency.Appointment;
using App.Core.Models.Agency.Appointment;
using Dapper;
using Domain.Entities.Organization;
using Domain.Entities.Patient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency.Appointment
{
    [TransientService]
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppOrganizationDbContext _organizationdbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateProvider _emailTemplateProvider;
        private readonly IDapperContext _dapperContext;
        private readonly ISaveGetFiles _saveGetFiles;
        public AppointmentService(IAppOrganizationDbContext organizationdbContext, ICurrentUserService currentUserService,
       IEmailService emailService, IDapperContext dapperContext, IEmailTemplateProvider emailTemplateProvider, ISaveGetFiles saveGetFiles)
        {
            _organizationdbContext = organizationdbContext;
            _currentUserService = currentUserService;
            _emailService = emailService;
            _dapperContext = dapperContext;
            _emailTemplateProvider = emailTemplateProvider;
            _saveGetFiles = saveGetFiles;
        }
        public async Task<AppResponse<ClientAppointmentDto>> AddUpdateClientAppointment(ClientAppointmentDto clientAppointmentDto)
        {
            string recurrencJsonString = "";

            if (clientAppointmentDto.RecurrencePattern != null)
            {
                recurrencJsonString = JsonConvert.SerializeObject(clientAppointmentDto.RecurrencePattern);
            };

            string addOnAppointmentType = "";
            if (clientAppointmentDto.addOnAppointmentType != null)
            {
                addOnAppointmentType = JsonConvert.SerializeObject(clientAppointmentDto.addOnAppointmentType);

            };

            var dbParams = new
            {
                AppointmentId = clientAppointmentDto.AppointmentId,
                ClientId = clientAppointmentDto.ClientId,
                StartDate = clientAppointmentDto.StartDate,
                StartTime = clientAppointmentDto.StartTime,
                EndTime = clientAppointmentDto.EndTime,
                LocationID = clientAppointmentDto.LocationID,
                AppointmentTypeId = clientAppointmentDto.AppointmentTypeId,
                OrgMemberId = clientAppointmentDto.StaffId,//consider staffid as provider id
                Notes = clientAppointmentDto.Notes,
                IsActive = true,
                IsDeleted = false,
                ColorID = clientAppointmentDto.ColorId,
                StatusId = clientAppointmentDto.statusId,
                Fees = clientAppointmentDto.Fees,
                isNonPatient = clientAppointmentDto.isNonPatient,
                ChooseRoom = clientAppointmentDto.ChooseRoom,
                ModifierId = clientAppointmentDto.ModifierId,
                OrganizationId = _currentUserService.OrganizationId,
                isRecurring = clientAppointmentDto.isRecurring,
                ServiceUnit = clientAppointmentDto.ServiceUnit,
                isPaynow = clientAppointmentDto.isPaynow,
                //ClaimsCPTId = clientAppointmentDto.ClaimsCPTId,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                RecurrenceJson = recurrencJsonString,
                addOnAppointmentTypeJson = addOnAppointmentType,
                action = clientAppointmentDto.Action,
                groupId = clientAppointmentDto.groupId


            };

            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
               await connection.QueryFirstOrDefaultAsync<AppResponse>
               (
                   DapperConstants.usp_admSaveClientAppointment,
                   dbParams,
                   commandType: CommandType.StoredProcedure
               )
           );

            if (result.IsSuccess)
            {

                var resultAppointmentDetails = await GetAppointmentReminderData(_currentUserService.OrganizationId, Convert.ToInt32(clientAppointmentDto.ClientId));

                if (resultAppointmentDetails.Count > 0)
                {
                    DateTime currentDate = DateTime.UtcNow;
                    var response = SendReminderEmail(resultAppointmentDetails[0], clientAppointmentDto.StartDate, resultAppointmentDetails[0].PrimaryEmail, clientAppointmentDto.StartTime);

                }


            }
            if (result.IsSuccess)
            {
                return AppResponse.Success(clientAppointmentDto, result.Message, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail(clientAppointmentDto, result.Message, HttpStatusCodes.NotFound);
            }
        }
        public async Task<AppResponse<string>> DeleteAgencyClientAppointment(RemoveAppointmentRequest request)
        {
            var dbParams = new
            {
                AppointmentId = request.AppointmentId,
                isRecurring = request.IsRecurring,
                OrganizationId = _currentUserService.OrganizationId,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                action = "d"

            };

            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
               await connection.QueryFirstOrDefaultAsync<AppResponse>
               (
                   DapperConstants.usp_admSaveClientAppointment,
                   dbParams,
                   commandType: CommandType.StoredProcedure
            )
           );
            if (result.IsSuccess)
            {

                // var appointmenetdetails =await _organizationdbContext.Set<ClientAppointments>().AsNoTracking().Where(x => x.AppointmentId == request.AppointmentId).FirstOrDefaultAsync();
                var resultAppointmentDetails = await GetAppointmentReminderData(_currentUserService.OrganizationId, Convert.ToInt32(request.ClientId));

                if (resultAppointmentDetails.Count > 0)
                {
                    DateTime currentDate = DateTime.UtcNow;
                    var response = SendRemovedReminderEmail(resultAppointmentDetails[0], resultAppointmentDetails[0].StartDate, resultAppointmentDetails[0].PrimaryEmail, resultAppointmentDetails[0].StartTime.ToString("hh:mm tt"));
                }
            }

            return AppResponse.Success("", $"Appointment {CommonMessageTemplates.DeletedSuccessfully}", HttpStatusCodes.OK);

        }

        public async Task<AppResponse<ClientAppointmentResponse>> GetAllClientAppointmentDetails(ClientAppointmentRequestDto request)
        {
            ClientAppointmentResponse response = new ClientAppointmentResponse();
            List<AppointmentResponseDto> data = new List<AppointmentResponseDto>();
            var dbParams = new
            {
                OrganizationId = _currentUserService.OrganizationId,
                Startdate = request.StartDate,
                Enddate = request.EndDate,
                MemberId = request.MemberId,
                LocationId = request.LocationId,
                appointmentTypeId = request.AppointmentTypeId,
            };
            using var connection = _dapperContext.CreateOrganizationConnection();
            var result = (await connection.QueryMultipleAsync(DapperConstants.usp_admGetAllAppointmentdetails,
                   dbParams,
                            commandType: CommandType.StoredProcedure));

            var appointmentdetails = result.ReadAsync<AppointmentResponseVM1>().Result.ToList();
            var patientdeailInfo = result.ReadAsync<PatientDetails>().Result.ToList();
            var recurringdeailInfo = result.ReadAsync<RecurringDetails>().Result.ToList();
            data = appointmentdetails.Select(Usr => new AppointmentResponseDto()
            {
                ClientId = Usr.ClientId,
                AppointmentId = Usr.AppointmentId,
                StartDate = Usr.StartDate,
                StartTime = Usr.StartTime,
                EndTime = Usr.EndTime,
                LocationId = Usr.LocationID,
                PatientId = Usr.PatientId,
                AppointmentTypeId = Usr.AppointmentTypeId,
                StaffId = Usr.StaffId,
                ColorID = Usr.ColorID,
                Notes = Usr.Notes,
                IsActive = Usr.IsActive,
                isNonPatient = Usr.isNonPatient,
                Fees = Usr.Fees,
                ProfileImg = "",
                isRecurring = Usr.isRecurring,
                ServiceUnit = Usr.ServiceUnit,
                RecurringAppointmentId = Usr.RecurringAppointmentId,
                IsPrimeToBill = Usr.IsPrimeToBill,
                isCheckIn = Usr.isCheckIn,
                CheckInTime = Usr.CheckInTime,
                ColorCode = Usr.ColorCode,
                groupId = Usr.groupId,
                TimeZone = Usr.timeZone,
                Status = Usr.Status
            }).ToList();

            // _saveGetFiles.GetPatientDocuments(filename, userId)


            foreach (var item in data)
            {
                if (item.ClientId != null)
                {
                    item.PatientDetails = patientdeailInfo.Where(clientInfo => clientInfo.ClientId == item.ClientId)
                        .Select(Usr => new PatientDetails
                        {
                            PatientId = (int)Usr.ClientId,
                            FirstName = Usr.FirstName,
                            LastName = Usr.LastName,
                            PreferredName = Usr.PreferredName,
                            PatientName = string.IsNullOrEmpty(Usr.PreferredName) ? Usr.FirstName + " " + Usr.MiddleInitail + " " + Usr.LastName : Usr.PreferredName + " (" + Usr.FirstName + ") " + Usr.LastName,
                            MRN = Usr.MRN,
                            ImageUrl = item.groupId == 0 ? _saveGetFiles.GetPatientDocuments(Usr.ImageUrl, Convert.ToInt32(item.ClientId)) : string.Empty,
                            Phone = Usr.Phone == null ? "" : Usr.Phone,
                            //Phone = _applicationOrganizationDbContext.AgencyClientContactInfo.FirstOrDefault(x => x.ClientId == item.ClientId)?.Phone == null ? "" : _cryptoManager.DecryptText(_applicationOrganizationDbContext.AgencyClientContactInfo.FirstOrDefault(x => x.ClientId == item.ClientId)?.Phone)
                        }).FirstOrDefault();
                }
                item.PatientName = item.PatientDetails?.PatientName;
                if (item.RecurringAppointmentId != null)
                {
                    item.RecurringDetails = recurringdeailInfo.Where(recurring => recurring.RecurringAppointmentId == item.RecurringAppointmentId)
                        .Select(Usr => new RecurringDetails
                        {
                            RecurringScheduleId = Usr.RecurringScheduleId,
                            RepeatEvery = Usr.RepeatEvery,
                            WeekDayNames = Usr.WeekDayNames,
                            IsOneDay = Usr.IsOneDay,
                            OnTheDay = Usr.OnTheDay,
                            OnTheFirst_Second = Usr.OnTheFirst_Second,
                            OnTheMon_Tue = Usr.OnTheMon_Tue,
                            OnTheJan_Feb = Usr.OnTheJan_Feb,
                            Indefinite = Usr.Indefinite,
                            EndOnDate = Usr.EndOnDate,
                            endoccurence = Usr.endoccurence
                        }).FirstOrDefault();

                }
            }
            response.AppointmentResponseDto = data;

            return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);

        }
        public async Task<AppResponse<AppointmentResponseDto>> GetClientByAppointmentId(int ClientAppointmentId)
        {
            AppointmentResponseDto response = new AppointmentResponseDto();

            var dbParams = new
            {
                OrganizationId = _currentUserService.OrganizationId,
                AppointmentId = ClientAppointmentId,
            };
            using var connection = _dapperContext.CreateOrganizationConnection();
            var result = (await connection.QueryMultipleAsync(DapperConstants.usp_admGetAllAppointmentdetails,
                   dbParams,
                            commandType: CommandType.StoredProcedure));

            var appointmentdetails = result.ReadAsync<AppointmentResponseDto>().Result.FirstOrDefault(); ;
            var patientdeailInfo = result.ReadAsync<PatientDetails>().Result.ToList();
            var recurringdeailInfo = result.ReadAsync<RecurringDetails>().Result.ToList();
            var appointmentTypeAdd = result.ReadAsync<AppointmentTypeAddOnDTO>().Result.ToList();

            appointmentdetails.AppointmentTypeAdd = appointmentTypeAdd;


            if (appointmentdetails.ClientId != null)
            {
                appointmentdetails.PatientDetails = patientdeailInfo[0];
            }
            appointmentdetails.PatientName = appointmentdetails.PatientDetails?.PatientName;
            if (appointmentdetails.RecurringAppointmentId != null)
            {
                appointmentdetails.RecurringDetails = recurringdeailInfo.Where(recurring => recurring.RecurringAppointmentId == appointmentdetails.RecurringAppointmentId)
                        .Select(Usr => new RecurringDetails
                        {
                            RecurringScheduleId = Usr.RecurringScheduleId,
                            RepeatEvery = Usr.RepeatEvery,
                            WeekDayNames = Usr.WeekDayNames,
                            IsOneDay = Usr.IsOneDay,
                            OnTheDay = Usr.OnTheDay,
                            OnTheFirst_Second = Usr.OnTheFirst_Second,
                            OnTheMon_Tue = Usr.OnTheMon_Tue,
                            OnTheJan_Feb = Usr.OnTheJan_Feb,
                            Indefinite = Usr.Indefinite,
                            EndOnDate = Usr.EndOnDate,
                            endoccurence = Usr.endoccurence
                        }).FirstOrDefault();

            }
            if (appointmentdetails != null)
            {
                return AppResponse.Success(appointmentdetails, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail(appointmentdetails, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);
            }


        }
        public async Task<PagedResultDto<ClientDto>> GetClientList(int? ProviderId = 0, int? ClientId = 0, string? SearchText = "")
        {
            using var connection = _dapperContext.CreateOrganizationConnection();


            var result = (
              await connection.QueryAsync<ClientDto>
              (
                  DapperConstants.usp_admGetClientList,
                  new
                  {
                      MemberId = ProviderId,
                      OrganizationId = _currentUserService.OrganizationId,
                      ClientId = ClientId,
                      SearchText = SearchText,
                      UserId = _currentUserService.UserId

                  },
                  commandType: CommandType.StoredProcedure
              )
          ).AsList<ClientDto>();


            return new PagedResultDto<ClientDto> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };


        }

        public async Task<PagedResultDto<FilterClientDto>> FilterClientList(int? ProviderId = 0, int? ClientId = 0, string? SearchText = "")
        {
            using var connection = _dapperContext.CreateOrganizationConnection();


            var result = (
              await connection.QueryAsync<FilterClientDto>
              (
                  DapperConstants.usp_admGetClientList,
                  new
                  {
                      MemberId = ProviderId,
                      OrganizationId = _currentUserService.OrganizationId,
                      ClientId = ClientId,
                      SearchText = SearchText,
                      UserId = _currentUserService.UserId

                  },
                  commandType: CommandType.StoredProcedure
              )
          ).AsList<FilterClientDto>();


            return new PagedResultDto<FilterClientDto> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };


        }
        //Task<PagedResultDto<FilterClientDto>> FilterClientList(int? ProviderId, int? ClientId, string searchText = "");

        public async Task<PagedResultDto<MembersDto>> GetMemberList(string? SearchText = "", string? ids = "")
        {
            SearchText = SearchText == "0" ? "" : SearchText;
            if (string.IsNullOrEmpty(ids))
            {
                var result = await _organizationdbContext.Set<OrgMemberInfo>().AsNoTracking().Where(x => x.OrganizationId == _currentUserService.OrganizationId && x.IsActive == true && x.IsDeleted == false && x.IsClinicalMember == true && (x.FirstName + " " + x.LastName).Contains(SearchText)).OrderBy(x => x.FirstName).Select(Usr => new MembersDto
                {
                    OrgMemberId = Usr.OrgMemberId,
                    FirstName = Usr.FirstName,
                    MiddleName = Usr.MiddleName ?? "",
                    LastName = Usr.LastName,
                    UserId = Usr.UserId ?? 0
                }).ToListAsync();
                return new PagedResultDto<MembersDto> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };


            }
            else
            {
                string[] arryids = ids.Split(',');

                var result = await _organizationdbContext.Set<OrgMemberInfo>().AsNoTracking().Where(x => x.OrganizationId == _currentUserService.OrganizationId && x.IsActive == true && x.IsDeleted == false && x.IsClinicalMember == true && (x.FirstName + " " + x.LastName).Contains(SearchText) && arryids.Contains(x.OrgMemberId.ToString())).OrderBy(x => x.FirstName).Select(Usr => new MembersDto
                {
                    OrgMemberId = Usr.OrgMemberId,
                    FirstName = Usr.FirstName,
                    MiddleName = Usr.MiddleName ?? "",
                    LastName = Usr.LastName,
                    UserId = Usr.UserId ?? 0
                }).ToListAsync();
                return new PagedResultDto<MembersDto> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };

            }

        }
        public async Task<AppResponse<ProgressNoteResponseDto>> GetProgressNoteByAppointmentId(int AppointmentId)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();


            var result = (
              await connection.QueryAsync<ProgressNoteResponseDto>
              (
                  DapperConstants.usp_admGetProgressNoteByAppointmentId,
                  new
                  {
                      OrganizationId = _currentUserService.OrganizationId,
                      AppointmentId = AppointmentId
                  },
                  commandType: CommandType.StoredProcedure
              )
          ).FirstOrDefault<ProgressNoteResponseDto>();

            if (result == null)
            {
                return AppResponse.Fail(result, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);
            }
            else
            {
                return AppResponse.Success(result, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }

        }
        public async Task<AppResponse<int>> EnablePrgressNote(int ProgressNoteId, string Screen)
        {

            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
              await connection.ExecuteScalarAsync<int>
              (
                  DapperConstants.usp_admEnableProgressNote,
                  new
                  {
                      ProgressNoteId = ProgressNoteId,
                      OrganizationId = _currentUserService.OrganizationId,
                      UserId = _currentUserService.UserId,
                      IpAddress = _currentUserService.IpAddress,
                      Screen = Screen
                  },
                  commandType: CommandType.StoredProcedure
              )
          );
            if (result > 0)
            {
                return AppResponse.Success(result, "ProgressNote enabled", HttpStatusCodes.OK);
            }
            return AppResponse.Fail(result, "ProgressNote not enabled", HttpStatusCodes.NotModified);
        }

        public async Task<AppResponse<string>> PrimeToBillAppointment(int AppointmentId)
        {

            var app = await _organizationdbContext.Set<ClientAppointments>().AsNoTracking().Where(x => x.AppointmentId == AppointmentId).FirstOrDefaultAsync();

            if (app != null)
            {
                app.isPrimeToBill = true;
                _organizationdbContext.Set<ClientAppointments>().Update(app);
                await _organizationdbContext.SaveChangesAsync();
            }

            return AppResponse.Success("", CommonMessageTemplates.SetPrimeToBill, HttpStatusCodes.OK);

        }

        public async Task<PagedResultDto<Appointment24HoursRequest>> Get24HourPendingAppointment(int ClientId)
        {

            using var connection = _dapperContext.CreateOrganizationConnection();
            var result = (
              await connection.QueryAsync<Appointment24HoursRequest>
              (
                  DapperConstants.usp_admGet24HourPendingAppointments,
                  new
                  {
                      OrganizationId = _currentUserService.OrganizationId,
                      ClientId = ClientId
                  },
                  commandType: CommandType.StoredProcedure
              )
          ).AsList<Appointment24HoursRequest>();

            return new PagedResultDto<Appointment24HoursRequest> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };


        }

        public async Task<AppResponse<CheckInClientAppointmentRequest>> CheckInClientAppointment(CheckInClientAppointmentRequest checkInClientAppointmentRequest)
        {
            var strMessage = "Check-In Status Updated";
            var clientAppointment = await _organizationdbContext.Set<ClientAppointments>().Where(x =>
         x.AppointmentId == checkInClientAppointmentRequest.AppointmentId).FirstOrDefaultAsync();
            if (clientAppointment != null)
            {
                //Condition to check in client
                if (((bool)checkInClientAppointmentRequest.IsCheckIn) == true)
                {
                    strMessage = "Check-In Status Updated";
                    if (clientAppointment.isCheckIn == null || clientAppointment.isCheckIn == false)
                    {
                        clientAppointment.CheckInTime = DateTime.UtcNow;
                    }

                }
                //condition to check out client
                if (((bool)checkInClientAppointmentRequest.IsCheckIn) == false)
                {
                    clientAppointment.CheckOutTime = DateTime.UtcNow;
                    strMessage = "Check-Out Status Updated";
                }

                // isCheckIn is true then client checkIn else client is check out both flag are in one
                clientAppointment.isCheckIn = checkInClientAppointmentRequest.IsCheckIn;

                _organizationdbContext.Set<ClientAppointments>().Update(clientAppointment);
                await _organizationdbContext.SaveChangesAsync();
                return AppResponse.Success(checkInClientAppointmentRequest, strMessage, HttpStatusCodes.OK);
            }

            if (((bool)checkInClientAppointmentRequest.IsCheckIn) == true)
            { strMessage = "Check-In Status not Updated"; }
            else { strMessage = "Check-Out Status not Updated "; }

            return AppResponse.Fail(checkInClientAppointmentRequest, strMessage, HttpStatusCodes.NotModified);



        }

        public async Task<AppResponse<MasterRehabilitationModel>> ReminderToPatientsBeforetwoDayOfAppointment(int OrganizationId)
        {
            MasterRehabilitationModel data = new MasterRehabilitationModel();

            using var connection = _dapperContext.CreateOrganizationConnectionByOrganizationId(OrganizationId);


            var result = await GetAppointmentReminderData(OrganizationId, 0);
            //      (
            //    await connection.QueryAsync<OrgClientReminderVM>
            //    (
            //        DapperConstants.usp_admGetAllAppointmentToSendReminder,
            //        new
            //        {
            //            OrganizationId = _currentUserService.OrganizationId,
            //            AppointmentId = 0
            //        },
            //        commandType: CommandType.StoredProcedure
            //    )
            //).AsList<OrgClientReminderVM>();

            DateTime currentDate = DateTime.UtcNow;
            ClientAppointments resEmail = new ClientAppointments();


            foreach (var item in result)
            {
                var preferenceList = new List<int>();

                var preData = item.PreferenceId.Replace("[", "");
                preData = preData.Replace("]", " ");
                if (preData != " ")
                {
                    preferenceList = preData.Split(',').Select(Int32.Parse).ToList();

                    foreach (var preitem in preferenceList)
                    {

                        switch (preitem)
                        {
                            case 3:
                                if (!item.isSentSMS)
                                {
                                    string toPhone = "+1" + Regex.Replace(item.PrimaryPhone, @"[^\d]", "");
                                    var resSMS = SendReminderSMS(item, toPhone, item.StartTime.ToString("hh:mm tt"));
                                    if (!string.IsNullOrEmpty(resSMS.Result))
                                    {
                                        resEmail = _organizationdbContext.Set<ClientAppointments>().AsNoTracking().Where(x => x.AppointmentId == item.AppointmentId).FirstOrDefault();
                                        resEmail.isSentSMS = true;
                                        _organizationdbContext.Set<ClientAppointments>().Update(resEmail);
                                        await _organizationdbContext.SaveChangesAsync();
                                    }
                                }
                                break;

                            case 4:
                                if (!item.isSentSMS)
                                {

                                    string toPhone = "+1" + Regex.Replace(item.SecondaryPhone, @"[^\d]", "");

                                    toPhone = toPhone.Replace("(m)", " ").Trim();
                                    var resSMS = SendReminderSMS(item, toPhone, item.StartTime.ToString("hh:mm tt"));
                                    if (!string.IsNullOrEmpty(resSMS.Result))
                                    {
                                        resEmail = _organizationdbContext.Set<ClientAppointments>().AsNoTracking().Where(x => x.AppointmentId == item.AppointmentId).FirstOrDefault();
                                        resEmail.isSentSMS = true;
                                        _organizationdbContext.Set<ClientAppointments>().Update(resEmail);
                                        await _organizationdbContext.SaveChangesAsync();
                                    }
                                }
                                break;

                            case 5:
                                if (!item.isSentReminderMail)
                                {
                                    var response = SendReminderEmail(item, currentDate, item.PrimaryEmail, item.StartTime.ToString("hh:mm tt"));
                                    try
                                    {
                                        if (response.Result)
                                        {
                                            resEmail = _organizationdbContext.Set<ClientAppointments>().AsNoTracking().Where(x => x.AppointmentId == item.AppointmentId).FirstOrDefault();
                                            resEmail.isSentReminderMail = true;
                                            _organizationdbContext.Set<ClientAppointments>().Update(resEmail);
                                            await _organizationdbContext.SaveChangesAsync();
                                        }
                                    }
                                    catch
                                    {

                                        throw;
                                    }

                                }
                                break;

                            case 6:
                                if (!item.isSentReminderMail)
                                {
                                    var response = SendReminderEmail(item, currentDate, item.SecondaryEmail, item.StartTime.ToString("hh:mm tt"));
                                    try
                                    {
                                        if (response.Result)
                                        {
                                            resEmail = _organizationdbContext.Set<ClientAppointments>().AsNoTracking().Where(x => x.AppointmentId == item.AppointmentId).FirstOrDefault();
                                            resEmail.isSentReminderMail = true;
                                            _organizationdbContext.Set<ClientAppointments>().Update(resEmail);
                                            await _organizationdbContext.SaveChangesAsync();
                                        }
                                    }
                                    catch
                                    {

                                        throw;
                                    }
                                }
                                break;
                        }
                    }
                }
            }
            return AppResponse.Success(data, CommonMessageTemplates.Available, HttpStatusCodes.OK);
        }


        public async Task<bool> SendRemovedReminderEmail(OrgClientReminderVM item, DateTime? currentDate, string email, string time)
        {

            //if (item != null && currentDate.DayOfWeek != DayOfWeek.Saturday && currentDate.DayOfWeek != DayOfWeek.Sunday)
            //{
            EmailOptions emailOptions = new EmailOptions();
            emailOptions.Subject = "APPOINTMENT REMOVED REMINDER! Do not reply. This inbox is not monitored.";
            var body = new StringBuilder();
            // var date = item.StartDate.ToString("yyyy-mm-dd");               
            //body.AppendFormat("Hi {0},", $"{item.FirstName}" + " " + $"{item.LastName}");
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("This is a friendly reminder of your upcoming  appointment with " + item.providerName + " on " + item.StartDate.ToString("MM/dd/yyyy") + " at " + time);
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("Please note that we do require 24 (business) hours notice in the event you need to reschedule or cancel your appointment in order to avoid an administrative fee.");
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("If you have any questions regarding your appointment, kindly contact Inspire Behavioral Health at: " + (string.IsNullOrEmpty(item.FacilitiePhone) == true ? " " : Convert.ToDouble(item.FacilitiePhone).ToString("(###) ###-####")));
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("Thank you, we look forward to seeing you soon!");
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("-The "+ _currentUserService.OrganizationName  + " Team");

            var contents = body.ToString();
            var templateContents = _emailTemplateProvider
                .GetTemplateContents(EmailTemplateOptions.AppointmentReminder);

            if (!string.IsNullOrWhiteSpace(templateContents))
            {
                templateContents = templateContents.Replace("{{user_name}}", $"{item.FirstName} {item.LastName}");
                templateContents = templateContents.Replace("{{provider_name}}", $"{item.providerName}");
                templateContents = templateContents.Replace("{{organization_team}}", $"{_currentUserService.OrganizationName}");
                templateContents = templateContents.Replace("{{facilitie_phone}}", $"{item.FacilitiePhone}");
                templateContents = templateContents.Replace("{{date}}", $"{item.StartDate.ToString("MM/dd/yyyy")}");
                templateContents = templateContents.Replace("{{time}}", $"{time}");

                contents = templateContents;
            }

            emailOptions.Body = contents;
            emailOptions.SenderDisplayName = _currentUserService.OrganizationName;
            var result = await _emailService.SendEmailAsync(emailOptions);

            //}

            return true;
        }

        public async Task<bool> SendReminderEmail(OrgClientReminderVM item, DateTime? currentDate, string email, string time)
        {

            //if (item != null && currentDate.DayOfWeek != DayOfWeek.Saturday && currentDate.DayOfWeek != DayOfWeek.Sunday)
            //{
            EmailOptions emailOptions = new EmailOptions();
            emailOptions.Subject = "APPOINTMENT REMINDER! Do not reply. This inbox is not monitored.";
            var body = new StringBuilder();
            // var date = item.StartDate.ToString("yyyy-mm-dd");               
            //body.AppendFormat("Hi {0},", $"{item.FirstName}" + " " + $"{item.LastName}");
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("This is a friendly reminder of your upcoming  appointment with " + item.providerName + " on " + item.StartDate.ToString("MM/dd/yyyy") + " at " + time);
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("Please note that we do require 24 (business) hours notice in the event you need to reschedule or cancel your appointment in order to avoid an administrative fee.");
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("If you have any questions regarding your appointment, kindly contact Inspire Behavioral Health at: " + (string.IsNullOrEmpty(item.FacilitiePhone) == true ? " " : Convert.ToDouble(item.FacilitiePhone).ToString("(###) ###-####")));
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("Thank you, we look forward to seeing you soon!");
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("-The "+ _currentUserService.OrganizationName  + " Team");

            var contents = body.ToString();
            var templateContents = _emailTemplateProvider
                .GetTemplateContents(EmailTemplateOptions.AppointmentReminder);
            time = time + "(" + item.Timezone + ")";

            if (!string.IsNullOrWhiteSpace(templateContents))
            {
                templateContents = templateContents.Replace("{{user_name}}", $"{item.FirstName} {item.LastName}");
                templateContents = templateContents.Replace("{{provider_name}}", $"{item.providerName}");
                templateContents = templateContents.Replace("{{organization_team}}", $"{_currentUserService.OrganizationName}");
                templateContents = templateContents.Replace("{{facilitie_phone}}", $"{item.FacilitiePhone}");
                templateContents = templateContents.Replace("{{date}}", $"{item.StartDate.ToString("MM/dd/yyyy")}");
                templateContents = templateContents.Replace("{{time}}", $"{time}");

                contents = templateContents;
            }

            emailOptions.Body = contents;
            emailOptions.SenderDisplayName = _currentUserService.OrganizationName;
            var result = await _emailService.SendEmailAsync(emailOptions);

            //}

            return true;
        }

        private async Task<string> SendReminderSMS(OrgClientReminderVM item, string phone, string time)
        {
            return string.Empty;
            //string smsContent = "Appt reminder for " + item.StartDate.ToString("MM/dd/yyyy") + " at " + time + " with " + item.providerName + ". Questions- pls call " + Convert.ToDouble(item.FacilitiePhone).ToString("+1(###) ###-####");

            //string accountSid = _configuration["twilio:accountsid"];
            //string authToken = _configuration["twilio:authtoken"];

            //string defaultTwilioPhoneNumber = _configuration["twilio:ConnectPhoneNumber"];
            //TwilioClient.Init(accountSid, authToken);
            //try
            //{

            //    var messageOptions = new CreateMessageOptions(
            //      new PhoneNumber(phone));
            //    messageOptions.From = new PhoneNumber(defaultTwilioPhoneNumber);
            //    messageOptions.Body = smsContent;
            //    var message = MessageResource.Create(messageOptions);
            //    if (message != null)
            //    {

            //        return message.Sid;
            //    }
            //    else
            //    {
            //        return string.Empty;
            //    }
            //}
            //catch 
            //{
            //    return string.Empty; ;
            //}

        }
        private async Task<List<OrgClientReminderVM>> GetAppointmentReminderData(int OrganizationId, int ClientId)
        {
            using var connection = _dapperContext.CreateOrganizationConnectionByOrganizationId(OrganizationId);

            var result = (
             await connection.QueryAsync<OrgClientReminderVM>
             (
                 DapperConstants.usp_admGetAllAppointmentToSendReminder,
                 new
                 {
                     OrganizationId = _currentUserService.OrganizationId,
                     ClientId = ClientId,
                     UserId = _currentUserService.UserId,
                     IpAddress = _currentUserService.IpAddress
                 },
                 commandType: CommandType.StoredProcedure
             )
         ).AsList<OrgClientReminderVM>();

            return result;

        }
        public async Task<AppResponse<AppointmentfilterRequestList>> GetListByLoginForAppointment()
        {


            AppointmentfilterRequestList response = new AppointmentfilterRequestList();
            var dbParams = new
            {
                OrganizationId = _currentUserService.OrganizationId,
                UserId = _currentUserService.UserId

            };
            using var connection = _dapperContext.CreateOrganizationConnection();
            var result = (await connection.QueryMultipleAsync(DapperConstants.usp_getAppointmentFilterList,
                   dbParams,
                            commandType: CommandType.StoredProcedure));

            response.ClientList = result.ReadAsync<RequestList>().Result.ToList();
            response.MemberList = result.ReadAsync<RequestList>().Result.ToList();
            response.LocationList = result.ReadAsync<RequestList>().Result.ToList();

            if (response != null)
            {
                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail(response, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);
            }
        }

        public async Task<PagedResultDto<PatientAppointmentRecords>> GetAppointmentRecords(RequestAppointmentRecord request)
        {
            var dbParams = new
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                SortColumn = request.SortColumn,
                SortOrder = request.SortOrder,
                ClientId = request.ClientId,
                MemberId = request.MemberId,
                Locationid = request.LocationId,
                OrganizationId = _currentUserService.OrganizationId,
                StartDate = request.StartDate,
                Enddate = request.EndDate,
                UserId = _currentUserService.UserId,
                Type = request.Type
            };


            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
                await connection.QueryAsync<PatientAppointmentRecords>
                (
                    DapperConstants.usp_apt_getAppointmentRecords,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList<PatientAppointmentRecords>(); ;

            return new PagedResultDto<PatientAppointmentRecords> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.FirstOrDefault()?.totalrecords ?? 0 };


        }


        public async Task<PagedResultDto<StaffAvailabilityCheckResponse>> CheckStaffAvailability(StaffAvailabilityCheckRequest request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
              await connection.QueryAsync<StaffAvailabilityCheckResponse>
              (
                  "[dbo].[usp_admCheckMemberAvailabilityonTime]",
                  new
                  {
                      providerId = request.ProviderId,
                      OrganizationId = _currentUserService.OrganizationId,
                      LocationId = request.LocationId,
                      StartDate = request.StartDate.ToString("MM/dd/yyyy"),
                      StartTime = request.StartTime,
                      TimeZone = request.timeZone,
                      AppointmentId = request.appointmentId,
                      duration = request.duration
                  },
                  commandType: CommandType.StoredProcedure
              )
          ).AsList<StaffAvailabilityCheckResponse>();

            return new PagedResultDto<StaffAvailabilityCheckResponse> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };


        }

        public async Task<PagedResultDto<GroupListResponse>> GetGroupList()
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
              await connection.QueryAsync<GroupListResponse>
              (
                  "[dbo].[usp_admGetAllGroupList]",
                  new
                  {
                      OrganizationId = _currentUserService.OrganizationId

                  },
                  commandType: CommandType.StoredProcedure
              )
          ).AsList<GroupListResponse>();
            return new PagedResultDto<GroupListResponse> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };

        }

        public Task<AppResponse<string>> AddUpdateAppointmentType(AppointmentTypeDto AppointmentTypeDtos)
        {
            throw new NotImplementedException();
        }

        public async Task<PagedResultDto<AppointmentType>> GetAppointmentTypeList(AppointmentTypeVM request)
        {

            AppointmentTypeDto ava = new AppointmentTypeDto();

            var result = await _organizationdbContext.Set<AppointmentTypeInfo>().AsNoTracking().Where(Usr => Usr.AppointmentId == request.AppointmentId && Usr.IsDeleted == false
            ).Select(Usr => new AppointmentType
            {
                AppointmentTypeInfoId = Usr.AppointmentTypeInfoId,
                AppointmentTypeId = Usr.AppointmentTypeId,
                Fees = Usr.Fees,
                ModifierId = Usr.ModifierId,
            }).ToListAsync();


            return new PagedResultDto<AppointmentType> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };
        }
    }
    //public Task<AppResponse<LastClientAppointmentDto>> GetLastAppointmentById(int patientId, string offset, int GroupId)
    //{
    //    throw new NotImplementedException();
    //}
}

