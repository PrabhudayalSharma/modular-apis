using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency;
using Dapper;
using Domain.Entities.Organization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace Infrastructure.Services.Agency
{
    //[TransientService]
    //public class MemberService : IMemberService
    //{
    //    //public Task<AppResponse<MemberDto>> AddUpdateMember(MemberDto memberDto)
    //    //{
    //    //    throw new NotImplementedException();
    //    //}

    //    //public Task<AppResponse<string>> DeleteMember(MemberRequestDto request)
    //    //{
    //    //    throw new NotImplementedException();
    //    //}

    //    //public Task<PagedResultDto<OrgMemberListDto>> GetOrgMemberList(OrgMemberListRequestDto request)
    //    //{
    //    //    throw new NotImplementedException();
    //    //}

    //    //public Task<PagedResultDto<MemberDetailsDto>> GetAllMemberDetails(MemberListRequestDto request)
    //    //{
    //    //    throw new NotImplementedException();
    //    //}

    //    //public Task<AppResponse<MemberProfileResponseDto>> GetMemberDetailsById(int OrgMemberUserId)
    //    //{
    //    //    throw new NotImplementedException();
    //    //}

    //    //public Task<AppResponse<ProviderSignature>> GetProviderSigneture(int ProviderId)
    //    //{
    //    //    throw new NotImplementedException();
    //    //}

    //    //public Task<AppResponse<string>> HasAgencyAccess(HasAgencyAccessDto request)
    //    //{
    //    //    throw new NotImplementedException();
    //    //}

    //    //public Task<AppResponse<string>> HasPortalAccess(HasPortalAccessDto request)
    //    //{
    //    //    throw new NotImplementedException();
    //    //}

    //    //public Task<AppResponse<string>> SetActiveIactive(SetActiveIactiveAgencyDto request)
    //    //{
    //    //    throw new NotImplementedException();
    //    //}
    //}

    [TransientService]
    public class MemberService : IMemberService
    {

        private readonly IAppOrganizationDbContext _organizationdbContext;

        private readonly ICryptoManager _cryptoManager;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUserLogInService _userLogInService;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateProvider _emailTemplateProvider;
        private readonly IDapperContext _dapperContext;
        private readonly ISaveGetFiles _saveGetFiles;
        public MemberService
        (
            ICurrentUserService currentUserService,
            IAppOrganizationDbContext organizationdbContext,
            ICryptoManager cryptoManager,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IUserLogInService userLogInService,
            IEmailService emailService,
            IDapperContext dapperContext,
            IEmailTemplateProvider emailTemplateProvider,
            ISaveGetFiles saveGetFiles
        )
        {
            _organizationdbContext = organizationdbContext;
            _cryptoManager = cryptoManager;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _currentUserService = currentUserService;
            _userLogInService = userLogInService;
            _emailService = emailService;
            _dapperContext = dapperContext;
            _emailTemplateProvider = emailTemplateProvider;
            _saveGetFiles = saveGetFiles;
        }

        public async Task<AppResponse<MemberDto>> AddUpdateMember(MemberDto memberDto)
        {
            string imageUrl = "";
            string SignatureUrl = "";
            bool isNew = false;
            using var transaction = _organizationdbContext.BeginTransaction();
            UserLoginDto userLogin = new UserLoginDto();
            try
            {

                if (memberDto.OrgMemberId == 0)
                {
                    isNew = true;
                    var CheckUser = _organizationdbContext.Set<User>().AsNoTracking().Where(x => x.IsActive &&
                       !x.IsDeleted && x.Email.Trim().ToLower() == memberDto.UserName.Trim().ToLower() && x.OrganizationId == _currentUserService.OrganizationId).FirstOrDefault();
                    if (CheckUser != null)
                    {
                        return AppResponse.Fail(memberDto, $"UserName {CommonMessageTemplates.Exists}", HttpStatusCodes.NoContent);

                    }
                    else
                    {
                        var password = memberDto.Password;
                        var userPassword = _cryptoManager.EncryptText($"{password}");
                        memberDto.OrganizationId = _currentUserService.OrganizationId;
                        var requestdetails = new User
                        {
                            Email = memberDto.UserName,
                            Password = userPassword,
                        };


                        var logdetails = new OrgMemberInfo()
                        {
                            OrgMemberId = 0,
                            OrganizationId = memberDto.OrganizationId,
                            HasPortalAccess = memberDto.HasPortalAccess,
                            ImageUrl = imageUrl,
                            SignatureUrl = SignatureUrl,
                            DateOfBirth = string.IsNullOrEmpty(memberDto.DateOfBirth) ? null : Convert.ToDateTime(memberDto.DateOfBirth),
                            DisplayName = memberDto.DisplayName,
                            FirstName = memberDto.FirstName,
                            LastName = memberDto.LastName,
                            IsClinicalMember = memberDto.IsClinicalMember,
                            MiddleName = memberDto.MiddleName,
                            Password = "",
                            SuffixId = memberDto.SuffixId,
                            TaxIdOrSSN = memberDto.TaxIdOrSSN,
                            UserName = memberDto.UserName,
                            SignatureOnFile = memberDto.SignatureOnFile,
                            Notes = memberDto.Notes,
                            InsuranceCompany = memberDto.InsuranceCompany,
                            AssignedRoleId = memberDto.AssignedRoleId
                        };

                        await _organizationdbContext.Set<OrgMemberInfo>().AddAsync(logdetails);
                        await _organizationdbContext.SaveChangesAsync();
                        //var memberData = _organizationdbContext.Set<OrgMemberInfo>().OrderByDescending(x => x.OrgMemberId).
                        // FirstOrDefault();
                        memberDto.OrgMemberId = logdetails.OrgMemberId;


                        if (memberDto.OrgMemberEduAndCreds != null)
                        {
                            foreach (var data in memberDto.OrgMemberEduAndCreds)
                            {
                                var eduAndCred = new OrgMemberEducationAndCred
                                {
                                    //  OrgMemberEducationAndCredId = data.OrgMemberEducationAndCredId,
                                    OrgMemberId = memberDto.OrgMemberId,
                                    Degree = data.Degree,
                                    Credentials = data.Credentials,
                                    CAQHid = data.CAQHid,
                                    NPI = data.NPI,
                                    StateLicense = data.StateLicense,
                                    StateLicenseStateId = data.StateLicenseStateId,
                                    SLExpirationDate = data.SLExpirationDate,
                                    StateLicense2 = data.StateLicense2,
                                    StateLicenseStateId2 = data.StateLicenseStateId2,
                                    SLExpirationDate2 = data.SLExpirationDate2,
                                    DEA = data.DEA,
                                    DEAExpirationDate = data.DEAExpirationDate,
                                    CDS = data.CDS,
                                    CDSEXpirationDate = data.CDSEXpirationDate,
                                    BoardAffiliationName = data.BoardAffiliationName,
                                    BoardID = data.BoardID,
                                    BoardExpirationDate = data.BoardExpirationDate,
                                    BoardAffiliationName2 = data.BoardAffiliationName2,
                                    BoardID2 = data.BoardID2,
                                    BoardExpirationDate2 = data.BoardExpirationDate2,
                                };

                                await _organizationdbContext.Set<OrgMemberEducationAndCred>().AddAsync(eduAndCred);
                                await _organizationdbContext.SaveChangesAsync();
                            }
                        }

                        foreach (var data in memberDto.OrgMemberContacts)
                        {
                            var contact = new OrgMemberContactInfo
                            {
                                OrgMemberContactInfoID = data.OrgMemberContactInfoID,
                                OrgMemberId = memberDto.OrgMemberId,
                                StreetAddress = data.StreetAddress,
                                City = data.City,
                                StateId = data.StateId,
                                ZipCode = data.ZipCode,
                                PhoneNumber = data.PhoneNumber,
                                OrgEmail = data.OrgEmail,
                                PersonalEmail = data.PersonalEmail,
                                DateOfHire = data.DateOfHire == null ? null : Convert.ToDateTime(data.DateOfHire),
                                Role = data.Role,
                                IncidentToSupervisor = data.IncidentToSupervisor
                            };

                            await _organizationdbContext.Set<OrgMemberContactInfo>().AddAsync(contact);
                            await _organizationdbContext.SaveChangesAsync();
                        }
                        if (memberDto.LocationId != null)
                        {
                            foreach (var data in memberDto.LocationId)
                            {
                                var location = new OrgMemberContactInfoLocation
                                {
                                    OrgMemberId = memberDto.OrgMemberId,
                                    Location = data,
                                };

                                await _organizationdbContext.Set<OrgMemberContactInfoLocation>().AddAsync(location);
                                await _organizationdbContext.SaveChangesAsync();
                            }
                        }
                        if (memberDto.ServiceId != null)
                        {
                            foreach (var data in memberDto.ServiceId)
                            {
                                OrgMembersServices OrgMembersServices = new OrgMembersServices
                                {
                                    OrgMemberUserId = memberDto.OrgMemberId,
                                    ServiceId = data
                                };
                                await _organizationdbContext.Set<OrgMembersServices>().AddAsync(OrgMembersServices);
                                await _organizationdbContext.SaveChangesAsync();
                            }
                        }
                        if (memberDto.SpecialityID != null)
                        {
                            foreach (var data in memberDto.SpecialityID)
                            {
                                OrgMembersSpeciality OrgMembersSpeciality = new OrgMembersSpeciality
                                {
                                    OrgMemberUserId = memberDto.OrgMemberId,
                                    SpecialityID = data
                                };
                                await _organizationdbContext.Set<OrgMembersSpeciality>().AddAsync(OrgMembersSpeciality);
                                await _organizationdbContext.SaveChangesAsync();
                            }


                        }
                        transaction.Commit();
                        userLogin.FirstName = memberDto.FirstName;
                        userLogin.LastName = memberDto.LastName;
                        userLogin.MemberId = memberDto.OrgMemberId;
                        userLogin.MobileNo = memberDto.OrgMemberContacts[0].PhoneNumber;
                        userLogin.UserTimeZone = memberDto.UserTimeZone;
                        userLogin.RoleId = (memberDto.IsClinicalMember ? 2 : 3);
                        userLogin.Email = memberDto.UserName;
                        userLogin.Password = memberDto.Password;
                        userLogin.UserId = 0;
                        userLogin.OrganizationId = _currentUserService.OrganizationId;
                        await CreateUpdateUserLoginSendMail(userLogin);

                        return AppResponse.Success(memberDto, $"Provider {CommonMessageTemplates.AddedSuccessfully}", HttpStatusCodes.OK);

                    }

                }
                else
                {

                    isNew = false;
                    memberDto.OrganizationId = _currentUserService.OrganizationId;
                    var OrgMember = _organizationdbContext
                           .Set<OrgMemberInfo>().Where(x => x.OrgMemberId == memberDto.OrgMemberId).FirstOrDefault();

                    var CheckUser = _organizationdbContext.Set<User>().AsNoTracking().Where(x => x.IsActive &&
                      !x.IsDeleted && x.Email.Trim().ToLower() == memberDto.UserName.Trim().ToLower() && x.UserId != OrgMember.UserId && x.OrganizationId == _currentUserService.OrganizationId).FirstOrDefault();

                    if (CheckUser != null)
                    {
                        return AppResponse.Fail(memberDto, $"UserName {CommonMessageTemplates.Exists}", HttpStatusCodes.NoContent);

                    }

                    if (!string.IsNullOrEmpty(memberDto.ImageData) && string.IsNullOrEmpty(memberDto.ImageUrl))
                    {
                        imageUrl = SaveFile(memberDto.ImageData, OrgMember.UserId ?? 0);
                    }
                    else
                    {
                        imageUrl = memberDto.ImageUrl;
                    }
                    if (!string.IsNullOrEmpty(memberDto.SignatureData) && string.IsNullOrEmpty(memberDto.SignatureimageUrl))
                    {
                        SignatureUrl = SaveFile(memberDto.SignatureData, OrgMember.UserId ?? 0);
                    }
                    else
                    {
                        SignatureUrl = memberDto.SignatureimageUrl;
                    }
                    if (OrgMember != null)
                    {
                        OrgMember.FirstName = memberDto.FirstName;
                        OrgMember.MiddleName = memberDto.MiddleName;
                        OrgMember.LastName = memberDto.LastName;
                        OrgMember.ImageUrl = imageUrl;
                        OrgMember.SignatureUrl = SignatureUrl;
                        OrgMember.OrgMemberId = memberDto.OrgMemberId;
                        OrgMember.OrganizationId = memberDto.OrganizationId;
                        OrgMember.SuffixId = memberDto.SuffixId;
                        OrgMember.DateOfBirth = string.IsNullOrEmpty(memberDto.DateOfBirth) ? null : Convert.ToDateTime(memberDto.DateOfBirth);
                        OrgMember.DisplayName = memberDto.DisplayName;
                        OrgMember.HasPortalAccess = memberDto.HasPortalAccess;
                        OrgMember.IsClinicalMember = memberDto.IsClinicalMember;
                        OrgMember.TaxIdOrSSN = memberDto.TaxIdOrSSN;
                        OrgMember.SignatureOnFile = memberDto.SignatureOnFile;
                        OrgMember.Notes = memberDto.Notes;
                        OrgMember.InsuranceCompany = memberDto.InsuranceCompany;
                        OrgMember.Password = "";
                        OrgMember.UserName = memberDto.UserName;
                        OrgMember.AssignedRoleId = memberDto.AssignedRoleId;
                        _organizationdbContext.Set<OrgMemberInfo>().Update(OrgMember);
                    }
                    await _organizationdbContext.SaveChangesAsync();
                    var MemberContactInfo = await _organizationdbContext
                               .Set<OrgMemberContactInfoLocation>().Where(x => x.OrgMemberId == memberDto.OrgMemberId).ToListAsync();

                    _organizationdbContext.Set<OrgMemberContactInfoLocation>().RemoveRange(MemberContactInfo);
                    var res = _organizationdbContext.SaveChanges();
                    //Location update
                    if (memberDto.LocationId != null)
                    {
                        foreach (var data in memberDto.LocationId)
                        {
                            var location = new OrgMemberContactInfoLocation
                            {
                                OrgMemberId = memberDto.OrgMemberId,
                                Location = data,
                            };

                            await _organizationdbContext.Set<OrgMemberContactInfoLocation>().AddAsync(location);
                            await _organizationdbContext.SaveChangesAsync();
                        }
                    }
                    //Ahency MemberContact update
                    foreach (var data in memberDto.OrgMemberContacts)
                    {

                        var MemberContactInfoRestult = _organizationdbContext.Set<OrgMemberContactInfo>().Where(x => x.OrgMemberId
                            == memberDto.OrgMemberId).FirstOrDefault();
                        if (MemberContactInfoRestult != null)
                        {
                            // MemberContactInfoRestult.OrgMemberContactInfoID = data.OrgMemberContactInfoID;
                            //MemberContactInfoRestult.OrgMemberId = data.OrgMemberId;
                            MemberContactInfoRestult.StreetAddress = data.StreetAddress;
                            MemberContactInfoRestult.City = data.City;
                            MemberContactInfoRestult.StateId = data.StateId;
                            MemberContactInfoRestult.ZipCode = data.ZipCode;
                            MemberContactInfoRestult.PhoneNumber = data.PhoneNumber;
                            MemberContactInfoRestult.OrgEmail = data.OrgEmail;
                            MemberContactInfoRestult.PersonalEmail = data.PersonalEmail;
                            MemberContactInfoRestult.DateOfHire = data.DateOfHire == null ? null : Convert.ToDateTime(data.DateOfHire);
                            MemberContactInfoRestult.Role = data.Role;
                            MemberContactInfoRestult.IncidentToSupervisor = data.IncidentToSupervisor;
                            _organizationdbContext.Set<OrgMemberContactInfo>().Update(MemberContactInfoRestult);
                        }
                        else
                        {
                            var contact = new OrgMemberContactInfo
                            {

                                OrgMemberId = memberDto.OrgMemberId,
                                StreetAddress = data.StreetAddress,
                                City = data.City,
                                StateId = data.StateId,
                                ZipCode = string.IsNullOrEmpty(data.ZipCode) ? string.Empty : data.ZipCode,
                                PhoneNumber = data.PhoneNumber,
                                OrgEmail = data.OrgEmail,
                                PersonalEmail = data.PersonalEmail,
                                DateOfHire = data.DateOfHire == null ? null : Convert.ToDateTime(data.DateOfHire),
                                Role = data.Role,
                                IncidentToSupervisor = data.IncidentToSupervisor
                            };

                            await _organizationdbContext.Set<OrgMemberContactInfo>().AddAsync(contact);
                        }
                        await _organizationdbContext.SaveChangesAsync();

                    }


                    if (memberDto.OrgMemberEduAndCreds != null)
                    {
                        foreach (var data in memberDto.OrgMemberEduAndCreds)
                        {
                            var eduinfo = _organizationdbContext.Set<OrgMemberEducationAndCred>().Where(x => x.OrgMemberId
                                == memberDto.OrgMemberId).FirstOrDefault();
                            if (eduinfo != null)
                            {
                                // eduinfo.OrgMemberId = data.OrgMemberId;
                                eduinfo.Degree = data.Degree;
                                eduinfo.Credentials = data.Credentials;
                                eduinfo.CAQHid = data.CAQHid;
                                eduinfo.NPI = data.NPI;
                                eduinfo.StateLicense = data.StateLicense;
                                eduinfo.StateLicenseStateId = data.StateLicenseStateId;
                                eduinfo.SLExpirationDate = data.SLExpirationDate;
                                eduinfo.StateLicense2 = data.StateLicense2;
                                eduinfo.StateLicenseStateId2 = data.StateLicenseStateId2;
                                eduinfo.SLExpirationDate2 = data.SLExpirationDate2;
                                eduinfo.DEA = data.DEA;
                                eduinfo.DEAExpirationDate = data.DEAExpirationDate;
                                eduinfo.CDS = data.CDS;
                                eduinfo.CDSEXpirationDate = data.CDSEXpirationDate;
                                eduinfo.BoardAffiliationName = data.BoardAffiliationName;
                                eduinfo.BoardID = data.BoardID;
                                eduinfo.BoardExpirationDate = data.BoardExpirationDate;
                                eduinfo.BoardAffiliationName2 = data.BoardAffiliationName2;
                                eduinfo.BoardID2 = data.BoardID2;
                                eduinfo.BoardExpirationDate2 = data.BoardExpirationDate2;
                                _organizationdbContext.Set<OrgMemberEducationAndCred>().Update(eduinfo);
                            }

                            else
                            {
                                var eduAndCred = new OrgMemberEducationAndCred
                                {
                                    //  OrgMemberEducationAndCredId = data.OrgMemberEducationAndCredId,
                                    OrgMemberId = memberDto.OrgMemberId,
                                    Degree = data.Degree,
                                    Credentials = data.Credentials,
                                    CAQHid = data.CAQHid,
                                    NPI = data.NPI,
                                    StateLicense = data.StateLicense,
                                    StateLicenseStateId = data.StateLicenseStateId,
                                    SLExpirationDate = data.SLExpirationDate,
                                    StateLicense2 = data.StateLicense2,
                                    StateLicenseStateId2 = data.StateLicenseStateId2,
                                    SLExpirationDate2 = data.SLExpirationDate2,
                                    DEA = data.DEA,
                                    DEAExpirationDate = data.DEAExpirationDate,
                                    CDS = data.CDS,
                                    CDSEXpirationDate = data.CDSEXpirationDate,
                                    BoardAffiliationName = data.BoardAffiliationName,
                                    BoardID = data.BoardID,
                                    BoardExpirationDate = data.BoardExpirationDate,
                                    BoardAffiliationName2 = data.BoardAffiliationName2,
                                    BoardID2 = data.BoardID2,
                                    BoardExpirationDate2 = data.BoardExpirationDate2,
                                };

                                await _organizationdbContext.Set<OrgMemberEducationAndCred>().AddAsync(eduAndCred);
                            }
                            await _organizationdbContext.SaveChangesAsync();
                        }
                    }

                    // For add/update OrgMembersServicess
                    var Servicess = await _organizationdbContext.Set<OrgMembersServices>().Where(x => x.OrgMemberUserId == memberDto.OrgMemberId).ToListAsync();
                    _organizationdbContext.Set<OrgMembersServices>().RemoveRange(Servicess);
                    _organizationdbContext.SaveChanges();

                    if (memberDto.ServiceId != null)
                    {
                        foreach (var data in memberDto.ServiceId)
                        {
                            OrgMembersServices OrgMembersServices = new OrgMembersServices
                            {
                                OrgMemberUserId = memberDto.OrgMemberId,
                                ServiceId = data
                            };
                            await _organizationdbContext.Set<OrgMembersServices>().AddAsync(OrgMembersServices);
                            await _organizationdbContext.SaveChangesAsync();
                        }
                    }
                    // For add/update OrgMembersSpecialitys
                    var Specialitys = await _organizationdbContext.Set<OrgMembersSpeciality>().Where(x => x.OrgMemberUserId == memberDto.OrgMemberId).ToListAsync();
                    _organizationdbContext.Set<OrgMembersSpeciality>().RemoveRange(Specialitys);
                    _organizationdbContext.SaveChanges();

                    if (memberDto.SpecialityID != null)
                    {
                        foreach (var data in memberDto.SpecialityID)
                        {
                            OrgMembersSpeciality OrgMembersSpeciality = new OrgMembersSpeciality
                            {
                                OrgMemberUserId = memberDto.OrgMemberId,
                                SpecialityID = data
                            };
                            await _organizationdbContext.Set<OrgMembersSpeciality>().AddAsync(OrgMembersSpeciality);
                            await _organizationdbContext.SaveChangesAsync();
                        }
                    }
                    userLogin.FirstName = memberDto.FirstName;
                    userLogin.LastName = memberDto.LastName;
                    userLogin.MemberId = memberDto.OrgMemberId;
                    userLogin.MobileNo = memberDto.OrgMemberContacts[0].PhoneNumber;
                    userLogin.UserTimeZone = memberDto.UserTimeZone;
                    userLogin.RoleId = (memberDto.IsClinicalMember ? 2 : 3);
                    userLogin.Email = memberDto.UserName;
                    userLogin.Password = memberDto.Password;
                    userLogin.UserId = OrgMember.UserId ?? 0;
                    userLogin.OrganizationId = _currentUserService.OrganizationId;
                    await CreateUpdateUserLoginSendMail(userLogin);

                    transaction.Commit();


                    return AppResponse.Success(memberDto, $"Provider {CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);

                }

            }
            catch
            {
                isNew = false;
                transaction.Rollback();
                throw;
            }
            finally
            {

                transaction.Dispose();
                if (isNew)
                {
                    await SaveNewUserImage(memberDto);
                }
            }




        }
        public async Task SaveNewUserImage(MemberDto memberDto)
        {
            try
            {
                var OrgMember = _organizationdbContext
                       .Set<OrgMemberInfo>().AsNoTracking().Where(x => x.OrgMemberId == memberDto.OrgMemberId).FirstOrDefault();
                var imageUrl = "";
                var SignatureUrl = "";
                if (!string.IsNullOrEmpty(memberDto.ImageData))
                {
                    imageUrl = SaveFile(memberDto.ImageData, OrgMember.UserId ?? 0);
                }
                if (!string.IsNullOrEmpty(memberDto.SignatureData))
                {
                    SignatureUrl = SaveFile(memberDto.SignatureData, OrgMember.UserId ?? 0);
                }
                //OrgMember.ImageUrl = imageUrl;
                //OrgMember.SignatureUrl = SignatureUrl;
                //_organizationdbContext.Set<OrgMemberInfo>().Update(OrgMember);
                using var connection = _dapperContext.CreateOrganizationConnection();
                string updateQuery = @"UPDATE [org].[OrgMemberInfo] SET imageUrl = @imageUrl,SignatureUrl=@SignatureUrl WHERE OrgMemberId = @OrgMemberId";

                var result = await connection.ExecuteAsync(updateQuery, new
                {
                    imageUrl,
                    SignatureUrl,
                    memberDto.OrgMemberId
                });
                // await _organizationdbContext.SaveChangesAsync();
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }
        private async Task CreateUpdateUserLoginSendMail(UserLoginDto userLogin)
        {
            var userLoginresponse = await _userLogInService.AddUpdateUserLogin(userLogin);

            if (userLoginresponse.IsSuccess)
            {
                EmailOptions emailOptions = new EmailOptions();
                emailOptions.Subject = "Forgot Username";

                var body = new StringBuilder();
                body.AppendFormat("Hi {0},", userLogin.FirstName + " " + userLogin.LastName);
                body.Append("<br />");
                body.Append("<br />");
                body.Append("User Log Information");
                body.Append("<br />");
                body.Append("<br />");
                body.Append("We received a request to send the username for your account.");
                body.Append("<br />");
                body.Append("<br />");
                body.Append("Below is details you can use it for login to the portal ");
                body.Append("<br />");
                body.Append("<br />");
                body.Append("UserName :<h2>" + userLogin.Email + "</h2>");
                body.Append("Password :<h2>" + userLogin.Password + "</h2>");

                var contents = body.ToString();
                var templateContents = _emailTemplateProvider
                    .GetTemplateContents(EmailTemplateOptions.ForgotUsernameTemplate);

                if (!string.IsNullOrWhiteSpace(templateContents))
                {
                    templateContents = templateContents.Replace("{{user_name}}", $"{userLogin.FirstName} {userLogin.LastName}");
                    templateContents = templateContents.Replace("{{user_email}}", userLogin.Email);
                    templateContents = templateContents.Replace("{{user_password}}", userLogin.Password);

                    contents = templateContents;
                }

                emailOptions.Body = contents;
                emailOptions.SenderDisplayName = _currentUserService.OrganizationName;
                await _emailService.SendEmailAsync(emailOptions);
            }
        }

        public string SaveFile(string fileData, int userId)
        {

            var strimageurl = _saveGetFiles.SaveUserDocuments(fileData, userId);
            return strimageurl;
        }
        public async Task<AppResponse<string>> DeleteMember(MemberRequestDto request)
        {
            var data = _organizationdbContext.Set<OrgMemberInfo>().Where(x => x.OrgMemberId
              == request.OrgMemberId && x.OrganizationId == _currentUserService.OrganizationId).FirstOrDefault();
            if (data != null)
            {
                _organizationdbContext.Set<OrgMemberInfo>().Remove(data);
                //data.IsDeleted = true;
                //data.IsActive = false;
                //_organizationdbContext.Set<OrgMemberInfo>().Update(data);
                await _organizationdbContext.SaveChangesAsync();

                return AppResponse.Success("", $"Provider {CommonMessageTemplates.DeletedSuccessfully}", HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail("", $"Provider {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);
            }
        }

        public async Task<PagedResultDto<OrgMemberListDto>> GetOrgMemberList(OrgMemberListRequestDto request)
        {
            var result = await _organizationdbContext.Set<OrgMemberInfo>().AsNoTracking().Where(x => x.OrganizationId == _currentUserService.OrganizationId && x.IsClinicalMember == request.IsClinicalMember && x.IsActive && !x.IsDeleted).Select(data => new OrgMemberListDto()
            {
                OrgMemberId = data.OrgMemberId,
                FirstName = data.FirstName,
                LastName = data.LastName,
            }).ToListAsync();

            return new PagedResultDto<OrgMemberListDto> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };

        }

        public async Task<PagedResultDto<MemberDetailsDto>> GetAllMemberDetails(MemberListRequestDto request)
        {

            var dbParams = new
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                SortColumn = request.SortColumn,
                SortOrder = request.SortOrder,
                SearchText = request.SearchText,
                IsClinical = request.isClinical,
                StaffRoleId = request.RoleId,
                OrganizationId = _currentUserService.OrganizationId,
                IsActive = request.IsActive
            };


            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
                await connection.QueryAsync<MemberDetailsDto>
                (
                    DapperConstants.usp_admGetMemberList,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList<MemberDetailsDto>(); ;

            return new PagedResultDto<MemberDetailsDto> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.FirstOrDefault()?.totalrecords ?? 0 };


        }

        //public async Task<AppResponse<ClinicalStaffDetailsDto>> GetClinicalStaffDetailsById(int OrgMemberId)
        //{
        //    var response = await (from Usr in _organizationdbContext.Set<OrgMemberInfo>().AsNoTracking()
        //                          join UsrDtl in _organizationdbContext.Set<OrgMemberContactInfo>().AsNoTracking()
        //                          on Usr.OrgMemberId equals UsrDtl.OrgMemberId into userDetailGroup
        //                          from UsrDtl in userDetailGroup.DefaultIfEmpty()
        //                          where Usr.OrgMemberId == OrgMemberId
        //                          select new ClinicalStaffDetailsDto()
        //                          {
        //                              OrgMemberId = Usr.OrgMemberId,
        //                              OrganizationId = Usr.OrganizationId,
        //                              OrgEmail = UsrDtl != null ? UsrDtl.OrgEmail : null,
        //                              PersonalEmail = UsrDtl != null ? UsrDtl.PersonalEmail : null,
        //                              FirstName = Usr.FirstName,
        //                              MiddleName = Usr.MiddleName,
        //                              LastName = Usr.LastName,
        //                              DateOfBirth = Usr.DateOfBirth,
        //                              PhoneNo = UsrDtl != null ? UsrDtl.PhoneNumber : null,
        //                              Address = UsrDtl != null ? UsrDtl.StreetAddress : null,
        //                              ImageUrl = Usr.ImageUrl,
        //                              RoleId = UsrDtl != null ? UsrDtl.Role : null,
        //                              InsurancesAccepted = Usr.InsuranceCompany,
        //                              UserName= Usr.UserName
        //                          }).FirstOrDefaultAsync();

        //    response.RoleName = _organizationdbContext.Set<MasterRoles>().AsNoTracking().FirstOrDefault(role => role.RoleId == response.RoleId)?.RoleName;

        //    var loginresult = await _userLogInService.GetUserLogin(response.UserName, _currentUserService.OrganizationId);


        //    if (loginresult != null && loginresult.Data != null)
        //    {
        //        response.MemberAuthDetails.UserName = loginresult.Data.email;
        //        response.MemberAuthDetails.Password = loginresult.Data.password_hash;
        //    }

        //    //if (!System.String.IsNullOrEmpty(response.ImageUrl))
        //    //{
        //    //    response.ImageUrl = OnGet(response.ImageUrl);
        //    //}

        //    response.NPINumber = _organizationdbContext.Set<OrgMemberEducationAndCred>().AsNoTracking().FirstOrDefault(x => x.OrgMemberId == response.OrgMemberId)?.NPI;

        //    var specialities = _organizationdbContext.Set<MasterSpecialitys>().AsNoTracking().Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
        //    var services = _organizationdbContext.Set<MasterServices>().AsNoTracking().Where(x => x.IsActive == true && x.IsDeleted == false).ToList();

        //    var dataspeciality = _organizationdbContext.Set<OrgMembersSpeciality>().AsNoTracking().Where(x => x.OrgMemberUserId == response.OrgMemberId && x.IsActive == true && x.IsDeleted == false).ToList();
        //    var dataService = _organizationdbContext.Set<OrgMembersServices>().AsNoTracking().Where(x => x.OrgMemberUserId == response.OrgMemberId && x.IsActive == true && x.IsDeleted == false).ToList();

        //    response.GetOrgMemberSpeciality = (from usr in dataspeciality
        //                                          join UsrDtl in specialities on usr.SpecialityID equals UsrDtl.SpecialityID
        //                                          select new GetOrgMemberSpeciality()
        //                                          {
        //                                              SpecialityID = UsrDtl.SpecialityID,
        //                                              SpecialityName = UsrDtl.SpecialityName,
        //                                          }).ToList();

        //    response.GetOrgMemberServices = (from usr in dataService
        //                                        join UsrDtl in services on usr.ServiceId equals UsrDtl.ServiceId
        //                                        select new GetOrgMemberServices()
        //                                        {
        //                                            ServiceId = UsrDtl.ServiceId,
        //                                            ServiceName = UsrDtl.ServiceName,
        //                                        }).ToList();

        //    //response.GetMemberAuthDetails = await _organizationdbContext.Set<OrgMemberInfo>().AsNoTracking().Where(x => x.OrgMemberId == response.OrgMemberId).Select(member => new GetMemberAuthDetails
        //    //{
        //    //    UserName = _cryptoManager.DecryptText($"{member.UserName}"),
        //    //    Password = _cryptoManager.DecryptText($"{member.Password}")
        //    //}).FirstOrDefaultAsync();

        //    await Task.FromResult(response);

        //    if (response != null)
        //    {
        //        return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        //    }
        //    else
        //    {
        //        return AppResponse.Fail(response, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
        //    }


        //}

        public async Task<AppResponse<MemberProfileResponseDto>> GetMemberDetailsById(int OrgMemberUserId)
        {
            MemberProfileResponseDto response = new MemberProfileResponseDto();
            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (await connection.QueryMultipleAsync(DapperConstants.usp_admGetMemeberDetails,
                     new
                     {
                         OrgMemberId = OrgMemberUserId,
                         OrganizationId = _currentUserService.OrganizationId,
                     },
                             commandType: CommandType.StoredProcedure));



            response.OrgMemeberDetail = result.Read<MemberProfileDto>().FirstOrDefault();
            response.OrgMemberEduAndCreds = result.Read<OrgMemberEduAndCred>().FirstOrDefault();
            response.OrgMemberContacts = result.Read<OrgMemberContact>().FirstOrDefault();
            response.OrgMemberContactLocations = result.Read<OrgMemberContactLocation>().ToList();
            response.OrgMemberSpecialities = result.Read<OrgMemberSpeciality>().ToList();
            response.OrgMemberServices = result.Read<OrgMemberServices>().ToList();

            if (response.OrgMemeberDetail == null)
                return AppResponse.Success(response, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!string.IsNullOrEmpty(response.OrgMemeberDetail.ImageUrl))
            {
                response.OrgMemeberDetail.ImageData = _saveGetFiles.GetUserDocuments(response.OrgMemeberDetail.ImageUrl, response.OrgMemeberDetail.UserId);
            }

            if (!string.IsNullOrEmpty(response.OrgMemeberDetail.SignatureUrl))
            {
                response.OrgMemeberDetail.SingnatureData = _saveGetFiles.GetUserDocuments(response.OrgMemeberDetail.SignatureUrl, response.OrgMemeberDetail.UserId);
            }

            return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }

        //public async Task<AppResponse<MemberProfileDetailsDto>> GetMemberProfileDetailsById(int OrgMemberUserId)
        //{
        //    MemberProfileDetailsDto response = new MemberProfileDetailsDto();



        //    var specialities = _organizationdbContext.Set<MasterSpecialitys>().AsNoTracking().Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
        //    var services = _organizationdbContext.Set<MasterServices>().AsNoTracking().Where(x => x.IsActive == true && x.IsDeleted == false).ToList();

        //    response = await (from Usr in _organizationdbContext.Set<OrgMemberUser>().AsNoTracking()
        //                      join UsrDtl in _organizationdbContext.Set<OrgMembersDetails>().AsNoTracking() on Usr.OrgMemberUserId equals UsrDtl.OrgMemberUserId
        //                      select new MemberProfileDetailsDto()
        //                      {
        //                          OrgMemberUserId = UsrDtl.OrgMemberUserId,
        //                          OrganizationId = UsrDtl.OrganizationId,
        //                          Email = UsrDtl.Email,
        //                          GenderId = UsrDtl.GenderId,
        //                          FirstName = UsrDtl.FirstName,
        //                          MiddleName = UsrDtl.MiddleName,
        //                          LastName = UsrDtl.LastName,
        //                          DateOfBirth = UsrDtl.DateOfBirth,
        //                          PhoneNo = UsrDtl.PhoneNo,
        //                          Address = UsrDtl.Address,
        //                          ImageUrl = UsrDtl.ImageUrl,
        //                          NPI = UsrDtl.NPI,
        //                      }).Where(x => x.OrgMemberUserId == OrgMemberUserId).FirstOrDefaultAsync();


        //    var loginresult = await _userLogInService.GetUserLogin(response.Email, _currentUserService.OrganizationId);


        //    if (loginresult != null && loginresult.Data != null)
        //    {
        //        response.MemberAuthDetails.UserName = loginresult.Data.email;
        //        response.MemberAuthDetails.Password = loginresult.Data.password_hash;
        //    }


        //    //if (!System.String.IsNullOrEmpty(response.ImageUrl))
        //    //{
        //    //    response.ImageUrl = OnGet(response.ImageUrl);
        //    //}


        //    var dataspeciality = _organizationdbContext.Set<OrgMembersSpeciality>().AsNoTracking().Where(x => x.OrgMemberUserId == response.OrgMemberUserId && x.IsActive == true && x.IsDeleted == false).ToList();
        //    var dataService = _organizationdbContext.Set<OrgMembersServices>().AsNoTracking().Where(x => x.OrgMemberUserId == response.OrgMemberUserId && x.IsActive == true && x.IsDeleted == false).ToList();

        //    response.OrgMembersSpeciality = (from usr in dataspeciality
        //                                        join UsrDtl in specialities on usr.SpecialityID equals UsrDtl.SpecialityID
        //                                        select new GetOrgMemberSpeciality()
        //                                        {
        //                                            SpecialityID = UsrDtl.SpecialityID,
        //                                            SpecialityName = UsrDtl.SpecialityName,
        //                                        }).ToList();

        //    response.OrgMembersServices = (from usr in dataService
        //                                      join UsrDtl in services on usr.ServiceId equals UsrDtl.ServiceId
        //                                      select new GetOrgMemberServices()
        //                                      {
        //                                          ServiceId = UsrDtl.ServiceId,
        //                                          ServiceName = UsrDtl.ServiceName,
        //                                      }).ToList();

        //    //response.MemberAuthDetails = await _organizationdbContext.Set<OrgMemberUser>().AsNoTracking().Where(x => x.OrgMemberUserId == response.OrgMemberUserId).Select(member => new MemberAuthDetails
        //    //{
        //    //    UserName = _cryptoManager.DecryptText($"{member.UserName}"),
        //    //    Password = _cryptoManager.DecryptText($"{member.Password}")
        //    //}).FirstOrDefaultAsync();

        //    await Task.FromResult(response);

        //    if (response != null)
        //    {
        //        return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        //    }
        //    else
        //    {
        //        return AppResponse.Fail(response, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
        //    }


        //}

        public async Task<AppResponse<ProviderSignature>> GetProviderSigneture(int ProviderId)
        {
            var responce = new ProviderSignature();
            var data = await _organizationdbContext.Set<OrgMemberInfo>().AsNoTracking().Where(x => x.OrgMemberId
              == ProviderId && x.OrganizationId == _currentUserService.OrganizationId).FirstOrDefaultAsync();
            if (data != null)
            {
                if (!string.IsNullOrEmpty(data.SignatureUrl))
                {
                    // responce.providerSigneture = OnGet(dbProvider.SignatureUrl);
                    //return ResponseHelper.ServiceResponse(responce, true, "Record found", Convert.ToInt32(HttpStatusCodes.OK));
                    return AppResponse.Success(responce, $"Provider Signature {CommonMessageTemplates.Found}", HttpStatusCodes.OK);

                }
                else
                {
                    return AppResponse.Fail(responce, $"Provider Signature {CommonMessageTemplates.NotFound}", HttpStatusCodes.OK);

                }
            }
            return AppResponse.Fail(responce, $"Provider Signature {CommonMessageTemplates.NotFound}", HttpStatusCodes.OK);

        }

        public async Task<AppResponse<string>> HasAgencyAccess(HasAgencyAccessDto request)
        {
            var data = _organizationdbContext.Set<OrgMemberInfo>().Where(x => x.OrgMemberId
              == request.OrgMemberId && x.OrganizationId == _currentUserService.OrganizationId).FirstOrDefault();
            if (data != null)
            {
                data.HasOrgAccess = request.HasOrgAccess;
                _organizationdbContext.Set<OrgMemberInfo>().Update(data);
                await _organizationdbContext.SaveChangesAsync();

                return AppResponse.Success("", $"Agency access {CommonMessageTemplates.AssignedSuccessfully}", HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail("", $"Provider {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);
            }
        }

        public async Task<AppResponse<string>> HasPortalAccess(HasPortalAccessDto request)
        {
            var data = _organizationdbContext.Set<OrgMemberInfo>().Where(x => x.OrgMemberId
             == request.OrgMemberId && x.OrganizationId == _currentUserService.OrganizationId).FirstOrDefault();
            if (data != null)
            {
                data.HasPortalAccess = request.HasPortalAccess;
                _organizationdbContext.Set<OrgMemberInfo>().Update(data);
                await _organizationdbContext.SaveChangesAsync();

                return AppResponse.Success("", $"Portal access {CommonMessageTemplates.AssignedSuccessfully}", HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail("", $"Provider {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);
            }
        }

        public async Task<AppResponse<string>> SetActiveIactive(SetActiveIactiveAgencyDto request)
        {
            var data = _organizationdbContext.Set<OrgMemberInfo>().Where(x => x.OrgMemberId
             == request.OrgMemberId && x.OrganizationId == _currentUserService.OrganizationId).FirstOrDefault();
            if (data != null)
            {
                data.IsActive = request.IsActive;
                _organizationdbContext.Set<OrgMemberInfo>().Update(data);
                await _organizationdbContext.SaveChangesAsync();

                if (request.IsActive)
                {
                    return AppResponse.Success("", $"Provider {CommonMessageTemplates.ActivatedSuccessfully}", HttpStatusCodes.OK);

                }
                else
                {
                    return AppResponse.Success("", $"Provider {CommonMessageTemplates.DeactivatedSuccessfully}", HttpStatusCodes.OK);

                }
            }
            else
            {
                return AppResponse.Fail("", $"Provider {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);
            }
        }


        public async Task<string> GetImageData(string filename, int userId)
        {
            var result = userId == 0 ? _saveGetFiles.GetRawImage(filename) : _saveGetFiles.GetUserDocuments(filename, userId);

            await Task.Yield();
            return result;
        }
    }
}
