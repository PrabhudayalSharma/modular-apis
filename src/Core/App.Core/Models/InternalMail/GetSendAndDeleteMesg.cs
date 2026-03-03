using System.Collections.Generic;

namespace App.Core.Models.InternalMail
{
    public class GetSendAndDeleteMesg
    {
        public int UserId { get; set; }
        public int UserType { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? SearchText { get; set; }
        //public bool? GetAll { get; set; } = false;
        public string? SortField { get; set; } = "";
        public string? SortDirection { get; set; } = "";
    }
    public class GetInboxAndSentMessageListOfUser
    {
        public List<DeletedDataModel> deletedDataModels { get; set; }
        public int? TotalRecord { get; set; }
        public int? PageIndex { get; set; }
        public int? PageSize { get; set; }
    }

}
