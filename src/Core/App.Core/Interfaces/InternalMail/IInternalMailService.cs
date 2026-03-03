using App.Common.Models;
using App.Core.Models.InternalMail;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.InternalMail
{
    public interface IInternalMailService
    {
        Task<AppResponse<int>> Compose(MessageRequest messageComposeModel);
        Task<AppResponse<int>> ChangeFavouriteMessageStatus(int MessageId, bool FromInbox, bool IsFavourite);
        Task<AppResponse<int>> ChangeMessageStatus(int MessageId, bool Unread);
        Task<AppResponse<int>> DeleteInboxMessage(MessageDeleteModel messageDeleteModel);
        Task<AppResponse<int>> DeleteSentMessage(MessageDeleteModel messageDeleteModel);
        Task<AppResponse<ForwardMessageDetailModel>> ForwardMessages(int MessageId);
        Task<AppResponse<ForwardMessageDetailModel>> ReplyMessages(int MessageId);
        Task<AppResponse<MessageDetailModel>> GetMessageById(int MessageId);
        Task<AppResponse<MessageCountModel>> GetMessageCounts(int UserType);
        Task<AppResponse<List<DropdownResponse>>> UsersDropDown(DropDownRequest dropDownRequest);
        Task<AppResponse<List<InboxDataModel>>> GetAllInboxData(int UserId, string SearchText);
        Task<AppResponse<List<GetDocumentsListResponse>>> GetDocumentListByMessageId(int messageId);
        Task<AppResponse<List<InboxDataModel>>> GetSentMessageData(int UserId, string SearchText);
        Task<AppResponse<List<InboxDataModel>>> GetFavouriteMessageList(int UserId, string SearchText);
        Task<AppResponse<List<DeletedDataModel>>> GetInboxDeleteMessageList(int UserId, string SearchText);
        Task<AppResponse<List<DeletedDataModel>>> GetSentDeleteMessageList(int UserId, string SearchText);
        Task<PagedResultDto<GetInboxAndSentMessageListOfUser>> GetInboxAndSentMessageListOfUser(GetSendAndDeleteMesg request);
        Task<AppResponse<List<InboxDataModel>>> GetThreadMessages(int parentMessageId);
    }
}
