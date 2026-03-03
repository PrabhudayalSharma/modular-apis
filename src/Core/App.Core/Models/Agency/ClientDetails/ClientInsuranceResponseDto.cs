using System;

namespace App.Core.Models.Agency.ClientDetails
{
    public class ClientInsuranceResponseDto
    {
        public int ClientInsuranceAndSubscriberInfoId { get; set; }
        public int OrganizationId { get; set; }
        public int ClientId { get; set; }
        public string InsuranceCompanyName { get; set; } = string.Empty;
        public bool isDeleted { get; set; }
        public string InsuranceCompanyAddress { get; set; } = string.Empty;
        public int? CarrierPayerId { get; set; }
        public string InsuranceID { get; set; }
        public DateTime? InsuranceEndDate { get; set; }
        public DateTime? InsuranceIssueDate { get; set; }
        public string InsuranceGroupName { get; set; } = string.Empty;
        public string InsurancePlanName { get; set; } = string.Empty;
        public string InsuranceIdNumber { get; set; } = string.Empty;
        public string PrimaryInsuranceNotes { get; set; } = string.Empty;
        public bool? IsClientAndInsuredPersonSame { get; set; }
        public string InsuranceFrontImageUrl { get; set; } = string.Empty;
        public string InsuranceFrontImageUrlExt { get; set; } = string.Empty;
        public string InsuranceFrontImageUrlPath { get; set; } = string.Empty;
        public string InsuranceBackImageUrl { get; set; } = string.Empty;
        public string InsuranceBackImageUrlExt { get; set; } = string.Empty;
        public string InsuranceBackImageUrlPath { get; set; } = string.Empty;

        public bool IsActive { get; set; }
        public int InsuranceTypeId { get; set; }
        public string Copay { get; set; } = string.Empty;
        public string Coinsurance { get; set; } = string.Empty;
        public bool Deductible { get; set; }
        public int InsuranceCompanyId { get; set; }
        public InsuredPersonDetailsDto? InsuredPersonDetailsDto { get; set; }
    }

    public class InsuredPersonResponseDto
    {
        public int OrganizationId { get; set; }
        public int ClientId { get; set; }
        public DateTime? DOB { get; set; } // Nullable in case DOB is not available
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public int? GenderAssignedId { get; set; } // Nullable if gender is not assigned
        public string MiddleInitial { get; set; } // Assuming this can be null or empty
        public int? Suffix { get; set; } // Nullable in case suffix is not present
        public string Phone { get; set; }
        public string PrimaryAddress { get; set; }
        public string AptOrUnit { get; set; } // Apartment or unit information
        public string CityName { get; set; }
        public int StateId { get; set; }
        public string ZipCode { get; set; }
    }

}
