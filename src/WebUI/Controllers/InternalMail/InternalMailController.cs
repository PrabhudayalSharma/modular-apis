using App.Core.Interfaces.InternalMail;
using App.Core.Models.InternalMail;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.InternalMail
{
    [Route("api/[controller]")]
    [ApiController]
    public class InternalMailController : ControllerBase
    {
        private readonly ILogger<InternalMailController> _logger;
        private readonly IInternalMailService _mailService;
        public InternalMailController(ILogger<InternalMailController> logger, IInternalMailService mailService)
        {
            _logger = logger;
            _mailService = mailService;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> ComposeMail(MessageRequest messageRequest)
        {
            var result = await _mailService.Compose(messageRequest);
            return Ok(result);
        }

        [HttpGet("[action]/{MessageId}/{FromInbox}/{IsFavourite}")]
        public async Task<IActionResult> ChangeFavouriteMessageStatus(int MessageId, bool FromInbox, bool IsFavourite)
        {
            var result = await _mailService.ChangeFavouriteMessageStatus(MessageId, FromInbox, IsFavourite);
            return Ok(result);
        }

        [HttpGet("[action]/{MessageId}/{Unread}")]
        public async Task<IActionResult> ChangeMessageStatus(int MessageId, bool Unread)
        {
            var result = await _mailService.ChangeMessageStatus(MessageId, Unread);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> DeleteInboxMessage(MessageDeleteModel MessageDeleteModel)
        {
            var result = await _mailService.DeleteInboxMessage(MessageDeleteModel);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> DeleteSentMessage(MessageDeleteModel MessageDeleteModel)
        {
            var result = await _mailService.DeleteSentMessage(MessageDeleteModel);
            return Ok(result);
        }
        [HttpGet("[action]/{MessageId}")]
        public async Task<IActionResult> ForwardMessages(int MessageId)
        {
            var result = await _mailService.ForwardMessages(MessageId);
            return Ok(result);
        }
        [HttpGet("[action]/{MessageId}")]
        public async Task<IActionResult> ReplyMessages(int MessageId)
        {
            var result = await _mailService.ReplyMessages(MessageId);
            return Ok(result);
        }
        [HttpGet("[action]/{MessageId}")]
        public async Task<IActionResult> GetMessageById(int MessageId)
        {
            var result = await _mailService.GetMessageById(MessageId);
            return Ok(result);
        }
        [HttpGet("[action]/{UserType}")]
        public async Task<IActionResult> GetMessageCounts(int UserType)
        {
            var result = await _mailService.GetMessageCounts(UserType);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> UsersDropDown(DropDownRequest dropDownRequest)
        {
            var result = await _mailService.UsersDropDown(dropDownRequest);
            return Ok(result);
        }
        [HttpGet("[action]/{UserId}")]
        public async Task<IActionResult> GetAllInboxData(int UserId, string SearchText)
        {
            var result = await _mailService.GetAllInboxData(UserId, SearchText);
            return Ok(result);
        }
        [HttpGet("[action]/{messageId}")]
        public async Task<IActionResult> GetDocumentListByMessageId(int messageId)
        {
            var result = await _mailService.GetDocumentListByMessageId(messageId);
            return Ok(result);
        }
        [HttpGet("[action]/{UserId}")]
        public async Task<IActionResult> GetSentMessageData(int UserId, string SearchText)
        {
            var result = await _mailService.GetSentMessageData(UserId, SearchText);
            return Ok(result);
        }
        [HttpGet("[action]/{UserId}")]
        public async Task<IActionResult> GetFavouriteMessageList(int UserId, string SearchText)
        {
            var result = await _mailService.GetFavouriteMessageList(UserId, SearchText);
            return Ok(result);
        }
        [HttpGet("[action]/{UserId}")]
        public async Task<IActionResult> GetInboxDeleteMessageList(int UserId, string SearchText)
        {
            var result = await _mailService.GetInboxDeleteMessageList(UserId, SearchText);
            return Ok(result);
        }
        [HttpGet("[action]/{UserId}")]
        public async Task<IActionResult> GetSentDeleteMessageList(int UserId, string SearchText)
        {
            var result = await _mailService.GetSentDeleteMessageList(UserId, SearchText);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> GetInboxAndSentMessageListOfUser(GetSendAndDeleteMesg request)
        {
            var result = await _mailService.GetInboxAndSentMessageListOfUser(request);
            return Ok(result);
        }
        [HttpGet("[action]/{parentMessageId}")]
        public async Task<IActionResult> GetThreadMessages(int parentMessageId)
        {
            var result = await _mailService.GetThreadMessages(parentMessageId);
            return Ok(result);
        }
    }
}
