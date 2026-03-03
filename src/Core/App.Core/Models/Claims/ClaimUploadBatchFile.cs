using System;
using System.Collections.Generic;

namespace App.Core.Models.Claims
{
    public class ClaimUploadBatchFile
    {
    }
    public class MessageType
    {
        public string Fields { get; set; }
        public string MesgId { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
    }

    public class MessageResponse
    {
        public string Message { get; set; }
        public int ProviderId { get; set; }
        public int UserID { get; set; }

    }


    public class Claim
    {
        public string ClaimId { get; set; }
        public string ClaimMDId { get; set; }
        public string BatchId { get; set; }

        public string BillNpi { get; set; }

        public string BillTaxId { get; set; }

        public string Fdos { get; set; }

        public string Fileid { get; set; }

        public string Filename { get; set; }

        public string InsNumber { get; set; }

        public string PayerId { get; set; }

        public string Pcn { get; set; }

        public string SenderIcn { get; set; }

        public string SenderName { get; set; }

        public string SenderId { get; set; }

        public string Status { get; set; }

        public double TotalCharge { get; set; }

        public List<MessageType> Messages = new List<MessageType>();
    }

    public class Error
    {
        public string ErrorCode { get; set; }
        public string Error_Mesg { get; set; }
    }

    public class Result
    {
        public string Messages { get; set; }
        public List<Claim> Claims = new List<Claim>();

        public Error Error { get; set; }
    }

    public class ClaimSeconderyUploadModel
    {
        public int AppointmentId { get; set; }
        public int ClaimId { get; set; }
        public DateTime DOS { get; set; }
        public int PatientId { get; set; }
        public int InsuranceTypeId { get; set; }
        public int ClaimServiceLineId { get; set; }
    }

    public class ClaimTertiaryUploadModel
    {
        public int AppointmentId { get; set; }
        public int ClaimId { get; set; }
        public DateTime DOS { get; set; }
        public int PatientId { get; set; }
        public int InsuranceTypeId { get; set; }
        public int ClaimServiceLineId { get; set; }
    }
    public class ClaimUploadModel
    {
        public int AppointmentId { get; set; }
        public int ClaimId { get; set; }
        public DateTime DOS { get; set; }
        public int PatientId { get; set; }

    }

    public class MultipleClaimsUploadModel
    {
        public string ClaimIds { get; set; }
    }

    public class BatchIdModel
    {
        public int ClaimBatchId { get; set; }
        public string SubmittedClaimIds { get; set; }
    }

    public class SubClaimIds
    {
        public int ClaimId { get; set; }
        public int SubmittedClaimId { get; set; }

        public List<SubmittedServiceLines> ClaimSubmittedServiceLinesIds { get; set; }
    }

    public class SubmittedServiceLines
    {
        public int ClaimSubmittedServiceLineId { get; set; }
        public int ClaimServiceLineId { get; set; }
    }



}
