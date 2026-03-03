namespace App.Core.Models.SuperAdmin.Organizations
{
    public class OrganizationResponseDto
    {
        public int OrganizationId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string DeletedBy { get; set; }
        public string OrganizationName { get; set; }
        public string BusinessName { get; set; }
        public string Email { get; set; }
        public string ImagePath { get; set; }
        public string LastModifiedOn { get; set; }
        public string UserTimeZone { get; set; }
        public int? total_record { get; set; }
    }
    public class OrganizationResponseIDDto
    {
        public int OrganizationId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string OrganizationName { get; set; }
        public int OrganizationTypeId { get; set; }
        public bool VIP { get; set; }
        public string OrganizationDetails { get; set; }
        public string ContactPersonFirstName { get; set; }
        public string ContactPersonMiddleName { get; set; }
        public int? ContactPersonSuffix { get; set; }
        public string City { get; set; }
        public string ContactPersonLastName { get; set; }
        public string ContactPersonMobileNo { get; set; }
        public int? CountryID { get; set; }
        public string ContactPersonEmail { get; set; }
        public int? StateID { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public int ZipCode { get; set; }
        public int? ZipExtension { get; set; }
        public int? DatabaseDetailId { get; set; }
        public string OrganizationAccountNumber { get; set; }
        public string BusinessName { get; set; }
        public string OpeningTime { get; set; }
        public string Email { get; set; }
        public string ImagePath { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string UserTimeZone { get; set; }
        public string State { get; set; }
        public string CountryName { get; set; }
    }
    public class SetActiveInactiveOrganization
    {
        public int OrganizationId { get; set; }
        public bool IsActive { get; set; }
    }
}
