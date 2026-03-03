using System;

namespace App.Core.Models.Agency.ClientDetails
{
    public class ClientInfoAndInsuranceResponse
    {
        public int ClientId { get; set; }
        public int OrganizationId { get; set; }
        public DateTime? DOB { get; set; } // Nullable for DOB
        public string Username { get; set; }
        public string ClientName { get; set; }
        public bool IsActive { get; set; }
        public bool PortalAccess { get; set; }
        public string ImageUrl { get; set; }
        public int? OrgMemberId { get; set; } // Nullable if it can be null
        public int? PrescribingClinicianId { get; set; } // Nullable
        public string InsuranceId { get; set; } // Decrypted insurance number
        public int? InsuranceCompanyId { get; set; } // Nullable
        public string Phone { get; set; }
        public string PhoneGuid { get; set; } // To store GUID for the phone encryption
        public int? ClientContactInfoId { get; set; } // Nullable
        public string Clinician { get; set; }
        public DateTime CreatedOn { get; set; }
        public string InsuranceProvider { get; set; }
        public int TotalRecords { get; set; }
    }

}
