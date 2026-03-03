using System;

namespace App.Core.Models.SuperAdmin
{
    public class OrganizationRequestDto
    {
        public int RequestID { get; set; }
        public string OrganizationName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string ApartmentNumber { get; set; }
        public string City { get; set; }
        public string State { get; set; }

        public string CountryName { get; set; }
        public int CountryID { get; set; }
        public int StateID { get; set; }
        public string Zip { get; set; }
        public string ZipExtension { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Description { get; set; }
        public string Email { get; set; }
        public string Favicon { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public string Logo { get; set; }
        public string LogoPath { get; set; } = string.Empty;
        public string ContactPersonFirstName { get; set; }
        public string ContactPersonLastName { get; set; }
        public string ContactPersonMiddleName { get; set; }
        public string ContactPersonPhoneNumber { get; set; }
        public string RequestType { get; set; } = "New";
        public int OrganizationId { get; set; }
        public int PlanId { get; set; }
        public int ClientCount { get; set; }
        public string Status { get; set; } = "InProgress";
        public string UserTimeZone { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int DeletedBy { get; set; }
        public DateTime DeletedDate { get; set; }
        public string BusinessName { get; set; }
        public int DatabaseDetailId { get; set; }
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
        public int totalrecords { get; set; } = 0;
        public string Action { get; set; } = "A";
        public string ScreenName { get; set; } = "";

    }
}
