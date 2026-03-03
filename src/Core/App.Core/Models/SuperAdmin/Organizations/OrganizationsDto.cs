namespace App.Core.Models.SuperAdmin.Organizations
{
    public class OrganizationsDto
    {
        public int OrganizationId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool isLoginFirstTime { get; set; }
        public string Token { get; set; } = string.Empty;
        public string ResetToken { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public string UserTimeZone { get; set; }
        public string Action { get; set; }

        //OrganizationDetails
        public string OrganizationName { get; set; }
        public string OrganizationDetails { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public string ImagePath { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string ContactPersonFirstName { get; set; }
        public string ContactPersonMiddleName { get; set; }
        public string ContactPersonLastName { get; set; }
        public string ContactPersonEmail { get; set; }
        public string ContactPersonMobileNo { get; set; }
        public int? CountryID { get; set; }
        public int? StateID { get; set; }
        public string City { get; set; }
        public int? DatabaseDetailId { get; set; }
        public int? ContactPersonSuffix { get; set; }
        public int OrganizationTypeId { get; set; }
        public string OrganizationAccountNumber { get; set; }
        public bool VIP { get; set; }
        public int ZipCode { get; set; }
        public int? ZipExtension { get; set; }
        public string OpeningTime { get; set; }
        public string BusinessName { get; set; }

        public string State { get; set; }
        public string CountryName { get; set; }
        public string ScreenName { get; set; }
    }
}

