using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.InternalMail;
using App.Core.Models.Agency.Appointment;
using App.Core.Models.InternalMail;
using Dapper;
using Domain.Entities.Common;
using Domain.Entities.Organization;
using Domain.Entities.Patient;
using Domain.Entities.SuperAdmin;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.InternalMail
{
    [TransientService]
    public class InternalMailService : IInternalMailService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly IAppMasterDbContext _masterDbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly ISitePreferenceService _sitePreferenceService;
        private readonly IFileOperationService _fileOperationService;
        private readonly ISaveGetFiles _saveGetFiles;
        private readonly IDapperContext _dapperContext;

        public InternalMailService(ICryptoManager cryptoManager, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
            IAppMasterDbContext masterDbContext, ISitePreferenceService sitePreferenceService, IFileOperationService fileOperationService,
            ISaveGetFiles saveGetFiles, IDapperContext dapperContext)
        {
            _cryptoManager = cryptoManager;
            _dbContext = dbContext;
            _masterDbContext = masterDbContext;
            _currentUserService = currentUserService;
            _sitePreferenceService = sitePreferenceService;
            _fileOperationService = fileOperationService;
            _saveGetFiles = saveGetFiles;
            _dapperContext = dapperContext;
        }

        public async Task<AppResponse<int>> Compose(MessageRequest messageComposeModel)
        {
            var organzationId = _currentUserService.OrganizationId;
            var organizationDetails = await _masterDbContext.Set<OrganizationsDetail>()
                   .Where(o => o.OrganizationId == organzationId)
                   .Select(o => new { o.OrganizationName, o.MobileNo })
                   .FirstOrDefaultAsync();

            var roleId = await _dbContext.Set<User>()
                .Where(u => u.UserId == _currentUserService.UserId)
                .Select(u => u.RoleId)
                .FirstOrDefaultAsync();

            var organizationName = organizationDetails.OrganizationName;
            var mobileNumber = organizationDetails.MobileNo;
            var dbParams = new
            {
                OrganizationId = _currentUserService.OrganizationId,
                UserId = _currentUserService.UserId,
                RoleId = roleId ?? 0,
                Subject = messageComposeModel.Subject,
                Text = messageComposeModel.Text,
                IsFavourite = messageComposeModel.IsFavourite,
                FromUserId = messageComposeModel.FromUserId,
                FromUserType = messageComposeModel.FromUserType,
                ParentMessageId = (object)messageComposeModel.ParentMessageId ?? DBNull.Value
            };
            using var connection = _dapperContext.CreateOrganizationConnection();

            var response = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "usp_ComposeMessage",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            int responsStatus = Convert.ToInt32(response.Status);
            messageComposeModel.Id = Convert.ToInt32(response.MessageId);

            List<MessageRecepient> messageRecepients = new List<MessageRecepient>();
            foreach (var to in messageComposeModel.ToUserIds)
            {
                messageRecepients.Add(new MessageRecepient
                {
                    MessageId = messageComposeModel.Id,
                    ToUserID = to.ToUserId,
                    ToUserType = to.ToUserType,
                    MessageDate = DateTime.UtcNow,
                    CreatedBy = _currentUserService.UserId,
                    CreatedByUserType = roleId ?? 0,
                    CreatedOn = DateTime.UtcNow,
                    Unread = true
                });
            }
            await _dbContext.Set<MessageRecepient>().AddRangeAsync(messageRecepients);
            await _dbContext.SaveChangesAsync();
            if (messageComposeModel.Base64 != null && messageComposeModel.Base64.Count > 0)
            {
                SaveMessageDocuments(messageComposeModel, messageComposeModel.Id);
            }

            /*FromUser fromUser = new();
            FromUser toUser = new();
            switch (message.FromUserType)
            {
                case 4:
                    fromUser = _dbContext.Set<ClientInfo>().Where(x => x.ClientId == message.FromUserID).Select(y => new FromUser
                    {
                        UserType = message.FromUserType,
                        FirstName = _cryptoManager.DecryptText(y.FirstName),
                        LastName = _cryptoManager.DecryptText(y.LastName),
                    }).FirstOrDefault();

                    break;
                case 3:
                    fromUser = await _dbContext.Set<OrgMemberInfo>().Where(x => x.OrgMemberId == message.FromUserID).Select(y => new FromUser
                    {
                        UserType = message.FromUserType,
                        FirstName = y.FirstName,
                        LastName = y.LastName,
                    }).FirstOrDefaultAsync();
                    break;
                case 2:
                    fromUser = await _masterDbContext.Set<OrganizationsDetail>().Where(x => x.OrganizationId == message.FromUserID).Select(y => new FromUser
                    {
                        UserType = message.FromUserType,
                        FirstName = y.OrganizationName,
                        LastName = "",
                    }).FirstOrDefaultAsync();
                    break;
                    {
                    }
            }

            foreach (var to in messageComposeModel.ToUserIds)
            {
                switch (to.ToUserType)
                {
                    case 4:
                        toUser = await (from client in _dbContext.Set<ClientInfo>()
                                        join contact in _dbContext.Set<ClientContactInfo>()
                                        on client.ClientId equals contact.ClientId into conactGroup
                                        from contact in conactGroup.DefaultIfEmpty()
                                        where client.ClientId == to.ToUserId && contact.IsActive == true && contact.IsDeleted == false
                                        select (new FromUser
                                        {
                                            UserType = 1,
                                            FirstName = _cryptoManager.DecryptText(client.FirstName),
                                            LastName = _cryptoManager.DecryptText(client.LastName),
                                            Email = contact.PrimaryEmail != null ? _cryptoManager.DecryptText(contact.PrimaryEmail) : ""
                                        })
                            ).FirstOrDefaultAsync();

                        break;
                    case 3:
                        toUser = await (from provider in _dbContext.Set<OrgMemberInfo>()
                                        join contact in _dbContext.Set<OrgMemberContactInfo>()
                                        on provider.OrgMemberId equals contact.OrgMemberId into contactGroup
                                        from contact in contactGroup.DefaultIfEmpty()
                                        where provider.OrgMemberId == to.ToUserId
                                              && (contact == null || (contact.IsActive && !contact.IsDeleted))
                                        select new FromUser
                                        {
                                            UserType = 1,
                                            FirstName = provider.FirstName,
                                            LastName = provider.LastName,
                                            Email = contact != null ? contact.PersonalEmail : ""
                                        }
                                        ).FirstOrDefaultAsync();
                        break;
                    case 2:
                        toUser = await (from agency in _masterDbContext.Set<OrganizationsDetail>()
                                        where agency.OrganizationId == to.ToUserId
                                        select new FromUser
                                        {
                                            UserType = 1,
                                            FirstName = agency.OrganizationName,
                                            LastName = "",
                                            Email = agency.Email != null ? agency.Email : ""
                                        }
                                        ).FirstOrDefaultAsync();
                        break;
                        {
                        }
                }
                if (toUser != null && fromUser != null)
                {
                    if (!toUser.Email.IsNullOrEmpty())
                    {
                        var subject = $"{organizationName} - You Have a Message! Do not reply. This inbox is not monitored.";

                        var body = new StringBuilder();
                        body.AppendFormat("Hello  {0},", toUser.FirstName + " " + toUser.LastName);
                        body.Append("<br />");
                        body.Append("<br />");
                        body.Append("You have a message from " + fromUser.FirstName + " " + fromUser.LastName + " (" + GetUserType(fromUser.UserType) + ") in Inspire BH");
                        body.Append("<br />");
                        body.Append("<br />");
                        body.Append("Login here");
                        body.Append("<a href='https://app.trispiresolutions.com/login'>https://app.trispiresolutions.com/login</a>");
                        body.Append("<br />");
                        body.Append("<br />");
                        body.Append("-The IBH Team");
                        var bodycontent = body.ToString();

                        var result = await _sendGridEmail.SendMail(toUser.Email, subject, body.ToString(), string.Empty);
                    }
                }
            }*/

            return AppResponse.Success(1, "Message Sent", HttpStatusCodes.OK);
        }
        public async Task<AppResponse<int>> ChangeFavouriteMessageStatus(int MessageId, bool FromInbox, bool IsFavourite)
        {
            if (FromInbox)
            {
                MessageRecepient messageRecepient = _dbContext.Set<MessageRecepient>().Where(a => a.MessageId == MessageId && a.IsDeleted == false).FirstOrDefault();
                if (messageRecepient != null)
                {
                    messageRecepient.IsFavourite = IsFavourite;
                    messageRecepient.LastModifiedBy = _currentUserService.UserId;
                    messageRecepient.LastModifiedOn = DateTime.UtcNow;
                    _dbContext.Set<MessageRecepient>().Update(messageRecepient);
                    await _dbContext.SaveChangesAsync();

                    return AppResponse.Success(1, $"Favorite Status has been {CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);
                }
                return AppResponse.Fail(0, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);
            }
            else
            {
                Message message = _dbContext.Set<Message>().Where(a => a.Id == MessageId && a.IsDeleted == false).FirstOrDefault();
                if (message != null)
                {
                    message.IsFavourite = IsFavourite;
                    message.LastModifiedBy = _currentUserService.UserId;
                    message.LastModifiedOn = DateTime.UtcNow;
                    _dbContext.Set<Message>().Update(message);
                    await _dbContext.SaveChangesAsync();

                    return AppResponse.Success(1, $"Favorite Status has been {CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);
                }
                return AppResponse.Fail(0, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);
            }
        }
        public async Task<AppResponse<int>> ChangeMessageStatus(int MessageId, bool Unread)
        {
            var roleId = await _dbContext.Set<User>()
                .Where(u => u.UserId == _currentUserService.UserId)
                .Select(u => u.RoleId)
                .FirstOrDefaultAsync();

            MessageRecepient messageRecepient = _dbContext.Set<MessageRecepient>().Where(a => a.MessageId == MessageId && a.IsDeleted == false && a.ToUserID == _currentUserService.UserId && a.ToUserType == roleId).FirstOrDefault();
            if (messageRecepient != null)
            {
                messageRecepient.Unread = Unread;
                messageRecepient.LastModifiedBy = _currentUserService.UserId;
                messageRecepient.LastModifiedOn = DateTime.UtcNow;
                _dbContext.Set<MessageRecepient>().Update(messageRecepient);
                await _dbContext.SaveChangesAsync();

                return AppResponse.Success(1, $"Message Status has been {CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);
            }
            return AppResponse.Fail(0, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);
        }
        public async Task<AppResponse<int>> DeleteInboxMessage(MessageDeleteModel messageDeleteModel)
        {
            List<MessageRecepient> messageRecepientList = _dbContext.Set<MessageRecepient>().Where(a => messageDeleteModel.Id.ToList().Contains(a.MessageId) && a.IsDeleted == false).ToList();
            if (messageRecepientList.Count > 0 && messageRecepientList != null)
            {
                messageRecepientList.ForEach(a =>
                {
                    a.DeletedBy = _currentUserService.UserId;
                    a.DeletedOn = DateTime.UtcNow; a.IsDeleted = true;
                });
                _dbContext.Set<MessageRecepient>().RemoveRange(messageRecepientList);
                await _dbContext.SaveChangesAsync();
                return AppResponse.Success(1, $"Message Status has been {CommonMessageTemplates.DeletedSuccessfully}", HttpStatusCodes.OK);

            }
            return AppResponse.Fail(0, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);
        }
        public async Task<AppResponse<int>> DeleteSentMessage(MessageDeleteModel messageDeleteModel)
        {
            List<Message> messageList = _dbContext.Set<Message>().Where(a => messageDeleteModel.Id.Contains(a.Id) && a.IsDeleted == false).ToList();

            if (messageList != null && messageList.Count > 0)
            {
                messageList.ForEach(a => { a.DeletedBy = _currentUserService.UserId; a.DeletedOn = DateTime.UtcNow; a.IsDeleted = true; });
                _dbContext.Set<Message>().RemoveRange(messageList);
                await _dbContext.SaveChangesAsync();
                return AppResponse.Success(1, $"Message Status has been {CommonMessageTemplates.DeletedSuccessfully}", HttpStatusCodes.OK);
            }
            return AppResponse.Fail(0, "No messages were deleted.", HttpStatusCodes.NotFound);
        }
        public async Task<AppResponse<ForwardMessageDetailModel>> ForwardMessages(int MessageId)
        {
            ForwardMessageDetailModel forwardMessageDetailModel = new ForwardMessageDetailModel();
            using var connect = _dapperContext.CreateOrganizationConnection();
            var dbParam = new
            {
                MessageId = MessageId
            };

            var data = await connect.QueryAsync<MessageDetailModel>(
                "usp_ForwardMessages",
                dbParam,
                commandType: CommandType.StoredProcedure
            );
            var inboxDataList = data.ToList();

            if (!inboxDataList.Any())
            {
                return AppResponse.Fail(forwardMessageDetailModel, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);
            }

            //var inboxData = inboxDataList.First(); 
            var inboxData = inboxDataList.FirstOrDefault(x => x.MessageId == MessageId);

            forwardMessageDetailModel.MessageDate = inboxData.MessageDate;
            forwardMessageDetailModel.MessageId = inboxData.MessageId;
            forwardMessageDetailModel.FromName = inboxData.FromName;
            forwardMessageDetailModel.ToName = inboxData.ToName;
            forwardMessageDetailModel.FromUserId = inboxData.FromUserId;
            forwardMessageDetailModel.ToUserId = inboxData.ToUserId;
            forwardMessageDetailModel.Subject = inboxData.Subject;
            forwardMessageDetailModel.Text = inboxData.Text;
            forwardMessageDetailModel.ForwardReply = "Fwd: \n" +
                                                       "From: " + forwardMessageDetailModel.FromName + " \n" +
                                                       "Date: " + inboxData.MessageDate + " \n\n" +
                                                       "Message: \n" + inboxData.Text;

            return AppResponse.Success(forwardMessageDetailModel, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
        public async Task<AppResponse<ForwardMessageDetailModel>> ReplyMessages(int MessageId)
        {
            var data = await GetMessageById(MessageId);
            MessageDetailModel messageDetailModel = data.Data;
            ForwardMessageDetailModel forwardMessageDetailModel = new ForwardMessageDetailModel();
            if (messageDetailModel != null)
            {
                messageDetailModel.Subject = "Re: " + messageDetailModel.Subject;
                messageDetailModel.Text = messageDetailModel.Text;
                forwardMessageDetailModel = messageDetailModel.Adapt(forwardMessageDetailModel);
                forwardMessageDetailModel.ForwardReply = "On " + forwardMessageDetailModel.MessageDate + "  " + messageDetailModel.MessageDate.ToString("MM dd yyyy") + " wrote : \n ";
                forwardMessageDetailModel.ParentMessageId = messageDetailModel.MessageId;
                forwardMessageDetailModel.FromUserType = messageDetailModel.FromUserType;
                forwardMessageDetailModel.ToUserType = messageDetailModel.ToUserType;

                return AppResponse.Success(forwardMessageDetailModel, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            return AppResponse.Fail(forwardMessageDetailModel, CommonMessageTemplates.InternalServerError, HttpStatusCodes.InternalServerError);
        }
        public async Task<AppResponse<MessageDetailModel>> GetMessageById(int MessageId)
        {
            List<InboxDataModel> list = new List<InboxDataModel>();
            using var connect = _dapperContext.CreateOrganizationConnection();
            var dbParam = new
            {
                MessageId = MessageId
            };

            var data = await connect.QueryAsync<MessageDetailModel>(
                "usp_GetMessageDetailById",
                dbParam,
                commandType: CommandType.StoredProcedure
            );

            var messageDetail = data.FirstOrDefault();
            MessageDetailModel messageDetailModel = new MessageDetailModel
            {
                MessageId = messageDetail.MessageId,
                MessageDate = messageDetail.MessageDate,
                FromName = messageDetail.FromName,
                ToName = messageDetail.ToName,
                Thumbnail = messageDetail.Thumbnail,
                IsStaff = messageDetail.IsStaff,
                Subject = messageDetail.Subject,
                Text = messageDetail.Text,
                AttachedDocs = messageDetail.AttachedDocs,
                AttachedDocument = !string.IsNullOrEmpty(messageDetail.AttachedDocs)
               ? messageDetail.AttachedDocs.Split(',').ToList()
               : null,
                FromUserId = messageDetail.FromUserId,
                ToUserId = messageDetail.ToUserId,
                IsFavourite = messageDetail.IsFavourite,
                ParentMessageId = messageDetail.ParentMessageId,
                FromUserType = messageDetail.FromUserType,
                ToUserType = messageDetail.ToUserType
            };
            if (messageDetail != null && !string.IsNullOrEmpty(messageDetailModel.Thumbnail))
            {
                messageDetailModel.Thumbnail = messageDetail.FromUserType switch
                {
                    4 => _saveGetFiles.GetPatientDocuments(messageDetailModel.Thumbnail, messageDetail.ClientID),
                    2 => _saveGetFiles.GetUserDocuments(messageDetailModel.Thumbnail, messageDetail.FromUserId),   
                    1 => OnImageGet(messageDetailModel),
                    _ => messageDetailModel.Thumbnail
                };
                //messageDetailModel.AttachedDocument = !string.IsNullOrEmpty(messageDetailModel.AttachedDocs) ?
                //    messageDetailModel.AttachedDocs.Split(',').ToList() : null;
                //var documentResponse = await GetDocumentListByMessageId(messageDetailModel.MessageId);
                //if (documentResponse.IsSuccess)
                //{
                //    messageDetailModel.AttachedDocument = documentResponse.Data
                //        .Select(doc => doc.DocUrl)
                //        .ToList();
                //}

                return AppResponse.Success(messageDetailModel, CommonMessageTemplates.Found, HttpStatusCodes.OK);

            }
            return AppResponse.Fail(messageDetailModel, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

        }
        public async Task<AppResponse<MessageCountModel>> GetMessageCounts(int UserType)
        {
            MessageCountModel messageCountModel = new MessageCountModel();

            var roleId = await _dbContext.Set<User>()
               .Where(u => u.UserId == _currentUserService.UserId)
               .Select(u => u.RoleId)
               .FirstOrDefaultAsync();

            var UserId = _currentUserService.UserId;
            var UserTypeId = roleId;

            messageCountModel.FavouriteMessageCount = (decimal)_dbContext.Set<MessageRecepient>().Where(x => x.ToUserID == UserId && x.ToUserType == UserTypeId && x.IsDeleted == false && x.IsFavourite == true).Count();

            var inboxDeleteMsg = (decimal)_dbContext.Set<MessageRecepient>().Where(x => x.ToUserID == UserId && x.ToUserType == UserTypeId && x.IsDeleted == true).Count();
            var sentboxDeleteMsg = (decimal)_dbContext.Set<Message>().Where(x => x.FromUserID == UserId && x.FromUserType == UserTypeId && x.IsDeleted == true).Count();
            messageCountModel.DeletedMessageCount = inboxDeleteMsg + sentboxDeleteMsg;

            messageCountModel.SentboxCount = (decimal)
                _dbContext.Set<Message>().Where(x => x.FromUserID == UserId && x.FromUserType == UserTypeId && x.IsDeleted == false).Count();
            messageCountModel.InboxCount = (decimal)
                 _dbContext.Set<MessageRecepient>().Where(x => x.ToUserID == UserId && x.ToUserType == UserTypeId && x.IsDeleted == false).Count();
            messageCountModel.UnreadMessageCount = (decimal)
                 _dbContext.Set<MessageRecepient>().Where(x => x.ToUserID == UserId && x.ToUserType == UserTypeId && x.IsDeleted == false && x.Unread == true).Count();



            return AppResponse.Success(messageCountModel, CommonMessageTemplates.Found, HttpStatusCodes.OK);

        }
        private void SaveMessageDocuments(MessageRequest messageComposeModel, int messageId)
        {
            var s3Options = _sitePreferenceService.GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (s3Options == null || !s3Options.IsValid() || messageComposeModel.Base64 == null || !messageComposeModel.Base64.Any())
                return;

            List<MessageDocuments> messageDocs = new List<MessageDocuments>();

            foreach (var base64File in messageComposeModel.Base64)
            {
                var uniqueFileName = _fileOperationService.SaveRawFile(s3Options, base64File.Key);

                if (!string.IsNullOrEmpty(uniqueFileName))
                {
                    messageDocs.Add(new MessageDocuments
                    {
                        MessageID = messageId,
                        Name = base64File.Value,
                        DocUrl = uniqueFileName,
                        CreatedBy = _currentUserService.UserId,
                        CreatedOn = DateTime.UtcNow
                    });
                }
            }
            _dbContext.Set<MessageDocuments>().AddRangeAsync(messageDocs);
            _dbContext.SaveChangesAsync();
        }
        private string OnImageGet(MessageDetailModel messageDetailModel)
        {
            var options = _sitePreferenceService
                .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(messageDetailModel.Thumbnail))
                return null;

            var fileDetail = _fileOperationService.GetRawFile(options, messageDetailModel.Thumbnail);

            messageDetailModel.Thumbnail = fileDetail.FileName;

            var fileDetailInstance = new FileDetailDto
            {
                FileData = fileDetail.FileData,
                ContentType = fileDetail.ContentType,
                FileName = fileDetail.FileName
            };

            messageDetailModel.Thumbnail = fileDetailInstance.ToBase64String();

            return messageDetailModel.Thumbnail;
        }
        private string OnDocumentGet(GetDocumentsListResponse messageDetailModel)
        {
            var options = _sitePreferenceService
                .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(messageDetailModel.DocUrl))
                return null;

            var fileDetail = _fileOperationService.GetRawFile(options, messageDetailModel.DocUrl);

            messageDetailModel.DocUrl = fileDetail.FileName;

            var fileDetailInstance = new FileDetailDto
            {
                FileData = fileDetail.FileData,
                ContentType = fileDetail.ContentType,
                FileName = fileDetail.FileName
            };

            messageDetailModel.DocUrl = fileDetailInstance.ToBase64String();

            return messageDetailModel.DocUrl;
        }
        public async Task<AppResponse<List<DropdownResponse>>> UsersDropDown(DropDownRequest dropDownRequest)
        {
            List<DropdownResponse> list = new List<DropdownResponse>();
            var currentUserId = _currentUserService.UserId;
            var portalType = _currentUserService.PortalType;
            using var connect = _dapperContext.CreateOrganizationConnection();
            var dbParam = new
            {
                searchText = dropDownRequest.SearchText,
                organizationID = dropDownRequest.OrganizationID,
                currentUserId,
                portalType
            };
            var data1 = await connect.QueryAsync<DropdownResponse>(
                       "usp_GetDropdownList",
                       dbParam,
                       commandType: CommandType.StoredProcedure);

            list = data1.ToList();
            return AppResponse.Success(list, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
        public async Task<AppResponse<List<InboxDataModel>>> GetAllInboxData(int UserId, string SearchText)
        {
            List<InboxDataModel> list = new List<InboxDataModel>();
            using var connect = _dapperContext.CreateOrganizationConnection();
            var dbParam = new
            {
                UserId = UserId,
                SearchText = SearchText
            };
            var data = await connect.QueryAsync<InboxDataModel>(
                "usp_GetAllInboxData",
                dbParam,
                commandType: CommandType.StoredProcedure);

            list = data.ToList();
            foreach (var message in list)
            {
                var messageDetailModel = new MessageDetailModel { Thumbnail = message.Thumbnail };

                message.Thumbnail = message.FromUserType switch
                {
                    4 => _saveGetFiles.GetPatientDocuments(messageDetailModel.Thumbnail, message.ClientId),
                    2 => _saveGetFiles.GetUserDocuments(messageDetailModel.Thumbnail, message.FromUserID),
                    1 => OnImageGet(messageDetailModel),
                    _ => message.Thumbnail
                };

                var documentResponse = await GetDocumentListByMessageId(message.MessageId);
                if (documentResponse.IsSuccess)
                {
                    message.AttachedDocument = documentResponse.Data
                        .Select(doc => doc.DocUrl)
                        .ToList();
                }
            }
            return AppResponse.Success(list, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
        public async Task<AppResponse<List<GetDocumentsListResponse>>> GetDocumentListByMessageId(int messageId)
        {
            List<GetDocumentsListResponse> docs = new List<GetDocumentsListResponse>();
            docs = await _dbContext.Set<MessageDocuments>().Where(x => x.MessageID == messageId).Select(y => new GetDocumentsListResponse
            {
                DocumentId = y.Id,
                DocName = y.Name,
                DocUrl = y.DocUrl
            }).ToListAsync();
            if (docs.Count > 0)
            {
                foreach (var doc in docs)
                {
                    doc.DocUrl = OnDocumentGet(doc);
                }
                return AppResponse.Success(docs, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail(docs, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);
            }
        }
        public async Task<AppResponse<List<InboxDataModel>>> GetSentMessageData(int UserId, string SearchText)
        {
            List<InboxDataModel> list = new List<InboxDataModel>();
            using var connect = _dapperContext.CreateOrganizationConnection();
            var dbParam = new
            {
                UserId = UserId,
                SearchText = SearchText
            };

            var data = await connect.QueryAsync<InboxDataModel>(
                "usp_GetSentMessageData",
                dbParam,
                commandType: CommandType.StoredProcedure
            );

            list = data.ToList();
            foreach (var message in list)
            {
                var messageDetailModel = new MessageDetailModel { Thumbnail = message.Thumbnail };

                message.Thumbnail = message.ToUserType switch
                {
                    4 => _saveGetFiles.GetPatientDocuments(messageDetailModel.Thumbnail, message.ClientId),
                    2 => _saveGetFiles.GetUserDocuments(messageDetailModel.Thumbnail, message.ToUserId),
                    1 => OnImageGet(messageDetailModel),
                    _ => message.Thumbnail
                };

                var documentResponse = await GetDocumentListByMessageId(message.MessageId);
                if (documentResponse.IsSuccess)
                {
                    message.AttachedDocument = documentResponse.Data
                        .Select(doc => doc.DocUrl)
                        .ToList();
                }
            }

            return AppResponse.Success(list, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
        public async Task<AppResponse<List<InboxDataModel>>> GetFavouriteMessageList(int UserId, string SearchText)
        {
            List<InboxDataModel> list = new List<InboxDataModel>();
            using var connect = _dapperContext.CreateOrganizationConnection();
            var dbParam = new
            {
                UserId = UserId,
                SearchText = SearchText ?? ""
            };

            var data = await connect.QueryAsync<InboxDataModel>(
                "usp_GetFavouriteMessageList",
                dbParam,
                commandType: CommandType.StoredProcedure
            );

            list = data.ToList();
            foreach (var message in list)
            {
                var messageDetailModel = new MessageDetailModel { Thumbnail = message.Thumbnail };

                message.Thumbnail = message.FromUserType switch
                {
                    4 => _saveGetFiles.GetPatientDocuments(messageDetailModel.Thumbnail, message.ClientId),
                    2 => _saveGetFiles.GetUserDocuments(messageDetailModel.Thumbnail, message.FromUserID),
                    1 => OnImageGet(messageDetailModel),
                    _ => message.Thumbnail
                };
            }

            return AppResponse.Success(list, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
        public async Task<AppResponse<List<DeletedDataModel>>> GetInboxDeleteMessageList(int UserId, string SearchText)
        {
            List<DeletedDataModel> list = new List<DeletedDataModel>();
            using var connect = _dapperContext.CreateOrganizationConnection();
            var dbParam = new
            {
                UserId = UserId,
                SearchText = SearchText ?? ""
            };

            var data = await connect.QueryAsync<DeletedDataModel>(
                "usp_GetDeleteMessageList",
                dbParam,
                commandType: CommandType.StoredProcedure
            );

            list = data.ToList();
            foreach (var message in list)
            {
                var messageDetailModel = new MessageDetailModel { Thumbnail = message.Thumbnail };

                message.Thumbnail = message.FromUserType switch
                {
                    4 => _saveGetFiles.GetPatientDocuments(messageDetailModel.Thumbnail, message.ClientId),
                    2 => _saveGetFiles.GetUserDocuments(messageDetailModel.Thumbnail, message.FromUserID),
                    1 => OnImageGet(messageDetailModel),
                    _ => message.Thumbnail
                };
            }
            return AppResponse.Success(list, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
        public async Task<AppResponse<List<DeletedDataModel>>> GetSentDeleteMessageList(int UserId, string SearchText)
        {
            List<DeletedDataModel> list = new List<DeletedDataModel>();
            using var connect = _dapperContext.CreateOrganizationConnection();
            var dbParam = new
            {
                UserId = UserId,
                SearchText = SearchText ?? ""
            };

            var data = await connect.QueryAsync<DeletedDataModel>(
                "usp_GetSentDeletedMessageList",
                dbParam,
                commandType: CommandType.StoredProcedure
            );

            list = data.ToList();
            foreach (var message in list)
            {
                var messageDetailModel = new MessageDetailModel { Thumbnail = message.Thumbnail };

                message.Thumbnail = message.ToUserType switch
                {
                    4 => _saveGetFiles.GetPatientDocuments(messageDetailModel.Thumbnail, message.ClientId),
                    2 => _saveGetFiles.GetUserDocuments(messageDetailModel.Thumbnail, message.ToUserID),
                    1 => OnImageGet(messageDetailModel),
                    _ => message.Thumbnail
                };
            }
            return AppResponse.Success(list, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
        public async Task<PagedResultDto<GetInboxAndSentMessageListOfUser>> GetInboxAndSentMessageListOfUser(GetSendAndDeleteMesg request)
        {
            using var connect = _dapperContext.CreateOrganizationConnection();

            var dbParam = new
            {
                UserId = request.UserId,
                UserType = request.UserType,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                SearchText = request.SearchText ?? "",
                SortField = request.SortField ?? "Date",
                SortDirection = request.SortDirection ?? "desc"
            };

            var messages = await connect.QueryAsync<GetInboxAndSentMessageListOfUser>(
                "GetInboxAndSentMessageListOfUser",
                dbParam,
                commandType: CommandType.StoredProcedure
            );
            if (messages != null && messages.Any())
            {
                var totalRecords = messages.FirstOrDefault()?.TotalRecord ?? 0;

                var pagedResult = new PagedResultDto<GetInboxAndSentMessageListOfUser>
                {
                    Records = messages.ToList(),
                    TotalRecords = totalRecords,
                    PageNumber = request.PageNumber ?? 1,
                    PageSize = request.PageSize ?? 10
                };
                return pagedResult;
            }
            else
            {
                return new PagedResultDto<GetInboxAndSentMessageListOfUser>
                {
                    Records = new List<GetInboxAndSentMessageListOfUser>(),
                    TotalRecords = 0,
                    PageNumber = request.PageNumber ?? 1,
                    PageSize = request.PageSize ?? 10
                };
            }
        }
        public async Task<AppResponse<List<InboxDataModel>>> GetThreadMessages(int parentMessageId)
        {
            List<InboxDataModel> list = new List<InboxDataModel>();
            using var connect = _dapperContext.CreateOrganizationConnection();
            var dbParam = new
            {
                Id = _currentUserService.UserId,
                ParentMessageId = parentMessageId,
                OrganizationID = _currentUserService.OrganizationId,
            };

            var data = await connect.QueryAsync<InboxDataModel>(
                "usp_GetAllMessagesOfThread",
                dbParam,
                commandType: CommandType.StoredProcedure
            );

            list = data.ToList();
            foreach (var message in list)
            {
                var messageDetailModel = new MessageDetailModel { Thumbnail = message.Thumbnail };

                message.Thumbnail = message.ToUserType switch
                {
                    //4 => _saveGetFiles.GetPatientDocuments(messageDetailModel.Thumbnail, clientid),
                    //3 => _saveGetFiles.GetUserDocuments(messageDetailModel.Thumbnail, userId),
                    1 => OnImageGet(messageDetailModel),
                    _ => message.Thumbnail
                };
            }

            return AppResponse.Success(list, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
    }
}