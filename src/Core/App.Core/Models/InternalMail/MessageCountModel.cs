namespace App.Core.Models.InternalMail
{
    public class MessageCountModel
    {
        public decimal InboxCount { get; set; }
        public decimal SentboxCount { get; set; }
        public decimal FavouriteMessageCount { get; set; }
        public decimal DeletedMessageCount { get; set; }
        public decimal? UnreadMessageCount { get; set; } = 0;
    }
}
