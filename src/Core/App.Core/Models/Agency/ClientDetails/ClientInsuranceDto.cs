using System;
using System.Collections.Generic;

namespace App.Core.Models.Agency.ClientDetails
{
    public class ClientInsuranceDto
    {
        public int ClientInsuranceAndSubscriberInfoId { get; set; }
        public int ClientId { get; set; }
        public string InsuranceCompanyName { get; set; } = string.Empty;
        public string InsuranceCompanyAddress { get; set; } = string.Empty;
        public string? InsuranceID { get; set; }
        public DateTime? InsuranceEndDate { get; set; } = null;
        public DateTime? InsuranceIssueDate { get; set; } = null;
        public string InsuranceGroupName { get; set; } = string.Empty;
        public string InsurancePlanName { get; set; } = string.Empty;
        public string InsuranceIdNumber { get; set; } = string.Empty;
        public string? PrimaryInsuranceNotes { get; set; } = string.Empty;
        public bool? IsClientAndInsuredPersonSame { get; set; }
        public string InsuranceFrontImageUrl { get; set; } = string.Empty;
        public string InsuranceFrontImageUrlExt { get; set; } = string.Empty;
        public string InsuranceFrontImageUrlPath { get; set; } = string.Empty;
        public string InsuranceBackImageUrl { get; set; } = string.Empty;
        public string InsuranceBackImageUrlExt { get; set; } = string.Empty;
        public string InsuranceBackImageUrlPath { get; set; } = string.Empty;
        public int InsuranceTypeId { get; set; }
        public string Copay { get; set; } = string.Empty;
        public string Coinsurance { get; set; } = string.Empty;
        public bool Deductible { get; set; }
        public bool ShowInsuredPerson { get; set; }
        public int InsuranceCompanyId { get; set; }
        public int InsuredPersonDetailsInsuredPersonId { get; set; }
        public int ClientInsurancesInfoClientInsurancesInfoId { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string Action { get; set; }
        public string ScreenName { get; set; }

        public List<InsuredPersonDetailsDto> InsuredPersonDetailsDto { get; set; }
    }

    public class InsuredPersonDetailsDto
    {
        //client and insured person can be different

        //primary key
        public int InsuredPersonId { get; set; }
        //foreign key
        public int ClientId { get; set; }
        public string InsuredPersonFirstName { get; set; } = string.Empty;
        public string InsuredPersonLastName { get; set; } = string.Empty;
        public string? InsuredPersonMiddleName { get; set; } = string.Empty;
        public int? InsuredPersonGenderId { get; set; }
        public DateTime? InsuredPersonBirthDate { get; set; }
        public string InsuredPersonPhone { get; set; } = string.Empty;
        public int? RelationshipId { get; set; }
        public string InsuredPersonAddress { get; set; } = string.Empty;
        public string? InsuredPersonApartmentOrUnit { get; set; } = string.Empty;
        public int? CountryId { get; set; }
        public string CityName { get; set; } = string.Empty;
        public int? StateId { get; set; }
        public int? SuffixId { get; set; }
        public string ZipCode { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class ClientInsuranceActiveDto
    {
        public int ClientId { get; set; }
        public int InsuranceTypeId { get; set; }
        public bool IsActive { get; set; } = false;

    }
}
