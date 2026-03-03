using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.SupportTicket;
using Dapper;
using Domain.Entities.SuperAdmin;
using Domain.Entities.Support;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency
{
    [TransientService]
    public class SupportTicketService : ISupportTicketService
    {

        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly IAppMasterDbContext _masterContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<SupportTicket> _repository;
        private readonly ILogger<SupportTicketService> _logger;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly ISitePreferenceService _sitePreferenceService;
        private readonly IFileOperationService _fileOperationService;
        private readonly ISaveGetFiles _saveGetFiles;

        public SupportTicketService(IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IAppMasterDbContext masterContext, IOrganizationRepository<SupportTicket> repository, ILogger<SupportTicketService> logger,
             Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment,
             ISitePreferenceService sitePreferenceService, IFileOperationService fileOperationService,
            ISaveGetFiles saveGetFiles)
        {

            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _masterContext = masterContext;
            _repository = repository;
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _sitePreferenceService = sitePreferenceService;
            _fileOperationService = fileOperationService;
            _saveGetFiles = saveGetFiles;
        }
        public async Task<AppResponse<AddSupportTicketDto>> AddAgencySupportTicket(AddSupportTicketDto addTicketDto)
        {
            if (_currentUserService.UserRole == "Agency")
            {
                Random random = new Random();
                var ticketNo = random.Next(1111111, 9999999);
                SupportTicket supportTicket = new SupportTicket()
                {
                    OrganizationId = addTicketDto.OrganizationId,
                    TicketNumber = "TN" + ticketNo,
                    Subject = addTicketDto.Subject,
                    Comment = addTicketDto.Comment,
                    CategoryId = addTicketDto.CategoryId,
                    PriorityId = addTicketDto.PriorityId,
                    StatusId = 2, //Pending-2(Frontend)
                    TypeId = addTicketDto.TypeId,
                    IsRead = false,
                    ContactPersonName = addTicketDto.ContactPersonName,
                    ContactPersonEmail = addTicketDto.ContactPersonEmail,
                    ContactPersonPhone = addTicketDto.ContactPersonPhone,
                    IsSuperAdmin = 1
                };
                var addedTicket = await _repository.AddAsync(supportTicket);
                if (addedTicket != null)
                {
                    //No Need of this
                    //SupportTicketContactPersonDetails contactPersonDetails = new SupportTicketContactPersonDetails()
                    //{
                    //    SupportTicketId = supportTicket.SupportTicketId,
                    //    ContactPersonName = addTicketDto.ContactPersonName,
                    //    ContactPersonEmail = addTicketDto.ContactPersonEmail,
                    //    ContactPersonPhone = addTicketDto.ContactPersonPhone,
                    //    //CreatedBy = _currentUserService.UserId,
                    //    //CreatedOn = DateTime.Now,
                    //    //CreatedIpAddress = _currentUserService.IpAddress
                    //};
                    //await _dbContext.Set<SupportTicketContactPersonDetails>().AddAsync(contactPersonDetails);
                    //await _dbContext.SaveChangesAsync();

                    SupportTicketActivity supportTicketActivity = new SupportTicketActivity()
                    {
                        SupportTicketId = supportTicket.SupportTicketId,
                        Content = addTicketDto.Content,
                    };
                    await _dbContext.Set<SupportTicketActivity>().AddAsync(supportTicketActivity);
                    await _dbContext.SaveChangesAsync();

                    int i = 0;
                    foreach (var doc in addTicketDto.TicketDocumentUrl)
                    {
                        var docUrl = _saveGetFiles.SaveUserDocuments(doc, _currentUserService.UserId);

                        SupportTicketDocument supportTicketDocument = new SupportTicketDocument()
                        {
                            SupportTicketId = supportTicket.SupportTicketId,
                            TicketDocumentUrl = docUrl,
                            DocumentName = addTicketDto.DocumentName[i]
                        };
                        await _dbContext.Set<SupportTicketDocument>().AddAsync(supportTicketDocument);
                        await _dbContext.SaveChangesAsync();
                        i++;
                    }
                    return AppResponse.Success(addTicketDto, CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
                }
            }
            return AppResponse.Fail(addTicketDto, CommonMessageTemplates.SomethingWentWrong, HttpStatusCodes.BadRequest);
        }

        public async Task<PagedResultDto<SupportTicketResponseDto>> GetSupportTicketListByAgency(SupportTicketFilterDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                pageNumber = request.PageNumber,
                pageSize = request.PageSize,
                searchText = request.SearchText,
                organizationId = request.OrganizationId,
                startDate = request.StartDate,
                endDate = request.EndDate,
                categoryId = request.categoryId,
                contactUserId = request.ContactUserId,
                status = request.Status,
                userRole = _currentUserService.UserRole,
            };
            //usp_GetSupportTicketDetails
            var records = await connection.QueryAsync<SupportTicketResponseDto>(
                "usp_GetSupportTicketList_Org",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataList = records.ToList();
            if (_currentUserService.UserRole == "SuperAdmin")
            {
                dataList = dataList.Where(s => s.IsSuperAdmin == 1).ToList();
            }
            var ticketResponse = new PagedResultDto<SupportTicketResponseDto>
            {
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.TotalRecords ?? 0,
            };
            return ticketResponse;
        }
        public async Task<AppResponse<int>> GetSupportTicketCount()
        {
            var ticketCount = await _repository.ListAsync(x => !x.IsDeleted);
            if (ticketCount != null && ticketCount.Count > 0)
            {
                return AppResponse.Success(ticketCount.Count(), CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail(0, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }
        }
        public async Task<AppResponse<int>> DeleteIsReadStatusTicketStatus(CloseTicketDto closeTicketDto)
        {
            var ticket = await _repository.GetByIdAsync(closeTicketDto.SupportTicketId);
            if (ticket == null)
            {
                return AppResponse.Fail(0, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }
            if (closeTicketDto.Action == "Delete")
            {
                ticket.DeletedOn = DateTime.Now;
                ticket.IsActive = false;
                ticket.IsDeleted = true;
                await _repository.DeleteAsync(ticket);
            }
            else if (closeTicketDto.Action == "ReadStatus")
            {
                ticket.IsRead = !ticket.IsRead;
                ticket.StatusId = closeTicketDto.StatusId;
            }
            else if (closeTicketDto.Action == "ChangeStatus")
            {
                if (closeTicketDto.StatusId.HasValue)
                {
                    ticket.StatusId = closeTicketDto.StatusId.Value;
                }
                if (closeTicketDto.CloseDate.HasValue)
                {
                    ticket.CloseDate = closeTicketDto.CloseDate.Value;
                }
                ticket.Comment = closeTicketDto.Comment;
            }
            else
            {
                return AppResponse.Fail(0, CommonMessageTemplates.SomethingWentWrong, HttpStatusCodes.BadRequest);
            }
            await _repository.UpdateAsync(ticket);
            return AppResponse.Success(1, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
        }
        public async Task<AppResponse<SupportTicketAccountDetailsDto>> GetOrganizationAccountNumber(int OrganizationId)
        {
            var org = await _masterContext.Set<OrganizationsDetail>().FirstOrDefaultAsync(x => x.OrganizationId == OrganizationId);

            if (org == null)
            {
                return AppResponse.Fail<SupportTicketAccountDetailsDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var orgDto = org.Adapt<SupportTicketAccountDetailsDto>();
            return AppResponse.Success(orgDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);

        }

        public async Task<AppResponse<TicketDetailsResponseDtos>> GetSupportTicketDetailsById(int SupportTicketId)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                SupportTicketId = SupportTicketId
            };

            using var multi = await connection.QueryMultipleAsync(
                "usp_GetSupportTicketDetails",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            // Read the first result set (ticket details)
            var ticketDto = await multi.ReadSingleOrDefaultAsync<TicketDto>();

            var orgdata = await _masterContext.Set<OrganizationsDetail>().FirstOrDefaultAsync(x => x.OrganizationId == ticketDto.OrganizationId);
            ticketDto.OrganizationName = orgdata.OrganizationName;
            ticketDto.OrganizationEmail = orgdata.Email;
            //ticketDto.imageData = orgdata.ImagePath;
            ticketDto.Category = ((TicketCategory)ticketDto.CategoryId).ToString().Replace("_", " ");
            ticketDto.Priority = ((TicketPriority)ticketDto.PriorityId).ToString();

            //if (!System.String.IsNullOrEmpty(ticketDto.imageData))
            //{
            //    //ticketDto.imageData = OnImageGet(ticketDto.imageData);
            //}

            // Read the second result set (ticket documents)
            var ticketDocumentsDto = (await multi.ReadAsync<TicketDocumentDto>()).ToList();

            var tcktcomments = _dbContext.Set<SupportTicketComments>().Where(x => x.SupportTicketId == SupportTicketId).ToList();
            List<CommentDetailsDto> commentDetailsDto = new List<CommentDetailsDto>();
            foreach (var comment in tcktcomments)
            {
                var Name = "";
                if (comment.SuperAdminLoginId != 0)
                {
                    var superAdmin = await _masterContext.Set<Domain.Entities.SuperAdmin.SuperAdmin>().FirstOrDefaultAsync(x => x.SuperAdminLoginId == comment.SuperAdminLoginId);
                    if (superAdmin != null)
                    {
                        Name = superAdmin.FirstName + " " + superAdmin.LastName;
                    }
                }
                SupportTicketCommentsDto ticketComments = new SupportTicketCommentsDto()
                {
                    SupportTicketCommentsId = comment.SupportTicketCommentsId,
                    Name = Name,
                    Content = comment.Content,
                    CreatedOn = comment.CreatedOn
                };

                var docs = await _dbContext.Set<SupportTicketCommentDocument>().Where(x => x.SupportTicketCommentsId == comment.SupportTicketCommentsId).ToListAsync();
                List<SupportTicketCommentDocumentDto> commentDocs = new List<SupportTicketCommentDocumentDto>();
                if (docs != null)
                {
                    foreach (var doc in docs)
                    {
                        SupportTicketCommentDocumentDto commentDoc = new SupportTicketCommentDocumentDto()
                        {
                            SupportTicketCommentDocumentId = doc.SupportTicketCommentDocumentId,
                            DocumentName = doc.DocumentName,
                            TicketCommentDocumentUrl = doc.TicketCommentDocumentUrl,
                            DocumentSize = doc.TicketCommentDocumentUrl == "" || doc.TicketCommentDocumentUrl == null ? "" : _saveGetFiles.GetFileSize(doc.TicketCommentDocumentUrl)
                        };
                        commentDocs.Add(commentDoc);
                    }
                }
                CommentDetailsDto Comment = new CommentDetailsDto()
                {
                    supportTicketCommentsDto = ticketComments,
                    supportTicketCommentDocumentDto = commentDocs
                };
                commentDetailsDto.Add(Comment);
            }

            // Combine the results into your response DTO
            var ticketDetailsResponseDto = new TicketDetailsResponseDtos
            {
                ticketDto = ticketDto,
                ticketDocumentsDto = ticketDocumentsDto,
                commentDocumentsDto = commentDetailsDto
            };

            return AppResponse.Success(ticketDetailsResponseDto, "Success", HttpStatusCodes.OK);

        }
        public async Task<AppResponse<AddSupportTicketCommentDto>> AddTicketComment(AddSupportTicketCommentDto ticketCommentdDto)
        {
            SupportTicketComments supportTicketComments = new SupportTicketComments()
            {
                SupportTicketId = ticketCommentdDto.SupportTicketId,
                SuperAdminLoginId = ticketCommentdDto.SuperAdminLoginId,
                Content = ticketCommentdDto.Content,
                CreatedOn = DateTime.Now,
            };
            await _dbContext.Set<SupportTicketComments>().AddAsync(supportTicketComments);
            var res = await _dbContext.SaveChangesAsync();
            if (res > 0)
            {
                int i = 0;
                foreach (var doc in ticketCommentdDto.TicketCommentDocumentUrl)
                {
                    var docUrl = _saveGetFiles.SaveUserDocuments(doc, _currentUserService.UserId);

                    SupportTicketCommentDocument supportTicketDocument = new SupportTicketCommentDocument()
                    {
                        SupportTicketId = supportTicketComments.SupportTicketId,
                        SupportTicketCommentsId = supportTicketComments.SupportTicketCommentsId,
                        TicketCommentDocumentUrl = docUrl,
                        DocumentName = ticketCommentdDto.DocumentName[i],
                    };
                    await _dbContext.Set<SupportTicketCommentDocument>().AddAsync(supportTicketDocument);
                    await _dbContext.SaveChangesAsync();
                    i++;
                }
                return AppResponse.Success(ticketCommentdDto, CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
            }
            return AppResponse.Fail(ticketCommentdDto, CommonMessageTemplates.SomethingWentWrong, HttpStatusCodes.BadRequest);
        }

    }
}