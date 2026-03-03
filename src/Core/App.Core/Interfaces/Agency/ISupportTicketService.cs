using App.Common.Models;
using App.Core.Models.Agency.SupportTicket;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface ISupportTicketService
    {
        Task<AppResponse<AddSupportTicketDto>> AddAgencySupportTicket(AddSupportTicketDto addTicketDto);
        Task<PagedResultDto<SupportTicketResponseDto>> GetSupportTicketListByAgency(SupportTicketFilterDto request);
        Task<AppResponse<int>> DeleteIsReadStatusTicketStatus(CloseTicketDto closeTicketDto);
        Task<AppResponse<int>> GetSupportTicketCount();
        Task<AppResponse<SupportTicketAccountDetailsDto>> GetOrganizationAccountNumber(int OrganizationId);
        Task<AppResponse<AddSupportTicketCommentDto>> AddTicketComment(AddSupportTicketCommentDto ticketCommentdDto);
        Task<AppResponse<TicketDetailsResponseDtos>> GetSupportTicketDetailsById(int SupportTicketId);
    }
}
