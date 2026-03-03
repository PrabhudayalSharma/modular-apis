using System;
namespace App.Core.Models.Patient
{
    public class ClientRequestDto
    {

        public int ClientRequestId { get; set; } = 0;
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string PreferredName { get; set; }
        public int Suffix { get; set; }

        public int GenderId { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string SSN { get; set; }

        public string CountryName { get; set; }
        public string StreetAddress { get; set; }

        public string City { get; set; }
        public string State { get; set; }
        public int CountryId { get; set; }
        public int StateId { get; set; }

        public string Zip { get; set; }

        public string MobileNo { get; set; }

        public string Reason { get; set; }

        public string PersonalEmail { get; set; }
        public string InsuranceCompany { get; set; }
        public string InsuranceID { get; set; }
        public string GroupNumber { get; set; }
        public string PolicyholderFName { get; set; }
        public string PolicyholderLName { get; set; }
        public DateTime? PhDateOfBirth { get; set; }
        public string Status { get; set; } = "Inprogress";
        public int OrganizationId { get; set; } = 0;
    }
    public class ClientResponseDto
    {

        public int ClientRequestId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string PreferredName { get; set; }
        public int Suffix { get; set; }
        public int GenderId { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string SSN { get; set; }

        public string CountryName { get; set; }
        public string StreetAddress { get; set; }

        public string City { get; set; }
        public string State { get; set; }
        public int CountryId { get; set; }
        public int StateId { get; set; }

        public string Zip { get; set; }

        public string MobileNo { get; set; }

        public string Reason { get; set; }

        public string PersonalEmail { get; set; }
        public string InsuranceCompany { get; set; }
        public string InsuranceID { get; set; }
        public string GroupNumber { get; set; }
        public string PolicyholderFName { get; set; }
        public string PolicyholderLName { get; set; }
        public DateTime PhDateOfBirth { get; set; }
        public int TotalRecord { get; set; }
        public int OrganizationId { get; set; }
        public string Status { get; set; }

    }

    public class PageFilterRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortColumn { get; set; }
        public string SortOrder { get; set; } = "ASC";
        public string SearchText { get; set; }
        public int OrganizationId { get; set; }
        public int ClientRequestId { get; set; }
    }
}
